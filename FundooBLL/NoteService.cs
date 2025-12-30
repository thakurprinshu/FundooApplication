using Data_Access_Layer.Repositories;
using Model_Layer.Entities;
using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business_Logic_Layer
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repo;
        private readonly RedisService _redis;

        public NoteService(INoteRepository repo, RedisService redis)
        {
            _repo = repo;
            _redis = redis;
        }

        // 🔑 Redis key helpers
        private string NoteKey(Guid noteId) => $"note:{noteId}";
        private string UserNotesKey(Guid userId) => $"user:{userId}:notes";

        // ---------------- CREATE ----------------
        public NoteResponseDTO Create(CreateNoteDTO dto, Guid userId)
        {
            var note = new Note
            {
                NoteId = Guid.NewGuid(),
                Title = dto.Title,
                Description = dto.Description,
                Color = dto.Color,
                UserId = userId,
                IsPinned = false,
                IsArchived = false,
                IsTrashed = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _repo.Add(note);

            _redis.Remove(UserNotesKey(userId));

            return MapToResponse(note);
        }

        public IEnumerable<NoteResponseDTO> GetAll(Guid userId)
        {
            string cacheKey = UserNotesKey(userId);

            var cached = _redis.Get<List<NoteResponseDTO>>(cacheKey);
            if (cached != null)
                return cached;

            var notes = _repo.GetAll(userId)
                             .Select(MapToResponse)
                             .ToList();

            _redis.SetWithExpiry(cacheKey, notes, TimeSpan.FromMinutes(5));

            return notes;
        }

        public NoteResponseDTO GetById(Guid noteId, Guid userId)
        {
            string cacheKey = NoteKey(noteId);

            var cached = _redis.Get<NoteResponseDTO>(cacheKey);
            if (cached != null)
                return cached;

            var note = _repo.GetById(noteId, userId);
            if (note == null) return null;

            var response = MapToResponse(note);

            _redis.SetWithExpiry(cacheKey, response, TimeSpan.FromMinutes(10));

            return response;
        }

        public bool MoveToTrash(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsTrashed = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool Restore(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsTrashed = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool DeletePermanent(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            _repo.Delete(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool Archive(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsArchived = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool Unarchive(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsArchived = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool Pin(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsPinned = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool Unpin(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsPinned = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        public bool ChangeColor(Guid noteId, Guid userId, string color)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.Color = color;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);

            ClearCache(noteId, userId);
            return true;
        }

        private void ClearCache(Guid noteId, Guid userId)
        {
            _redis.Remove(NoteKey(noteId));
            _redis.Remove(UserNotesKey(userId));
        }

        private NoteResponseDTO MapToResponse(Note note)
        {
            return new NoteResponseDTO
            {
                NoteId = note.NoteId,
                Title = note.Title,
                Description = note.Description,
                Color = note.Color,
                IsPinned = note.IsPinned,
                IsArchived = note.IsArchived,
                IsTrashed = note.IsTrashed,
                CreatedAt = note.CreatedAt
            };
        }
    }
}
