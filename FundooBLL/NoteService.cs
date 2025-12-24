using Data_Access_Layer.Repositories;
using FundooModel.Entities;
using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business_Logic_Layer
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repo;

        public NoteService(INoteRepository repo)
        {
            _repo = repo;
        }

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

            return MapToResponse(note);
        }

        public IEnumerable<NoteResponseDTO> GetAll(Guid userId)
        {
            return _repo.GetAll(userId)
                        .Select(MapToResponse);
        }

        public NoteResponseDTO GetById(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            return note == null ? null : MapToResponse(note);
        }

        public bool MoveToTrash(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsTrashed = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool Restore(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsTrashed = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool DeletePermanent(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            _repo.Delete(note);
            return true;
        }

        public bool Archive(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsArchived = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool Unarchive(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsArchived = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool Pin(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsPinned = true;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool Unpin(Guid noteId, Guid userId)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.IsPinned = false;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
        }

        public bool ChangeColor(Guid noteId, Guid userId, string color)
        {
            var note = _repo.GetById(noteId, userId);
            if (note == null) return false;

            note.Color = color;
            note.UpdatedAt = DateTime.UtcNow;
            _repo.Update(note);
            return true;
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
