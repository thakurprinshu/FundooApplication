using Data_Access_Layer.Repositories;
using Model_Layer.DTOs;
using Model_Layer.DTOs;
using Model_Layer.Entities;
using System;

namespace Business_Logic_Layer
{
    public class CollaboratorService : ICollaboratorService
    {
        private readonly ICollaboratorRepository _collabRepo;
        private readonly INoteRepository _noteRepo;
        private readonly IuserRepositories _userRepo;

        public CollaboratorService(
            ICollaboratorRepository collabRepo,
            INoteRepository noteRepo,
            IuserRepositories userRepo)
        {
            _collabRepo = collabRepo;
            _noteRepo = noteRepo;
            _userRepo = userRepo;
        }

        public bool Add(CollaboratorActionDTO dto, Guid ownerUserId)
        {
            var note = _noteRepo.GetById(dto.NoteId, ownerUserId);
            if (note == null) return false;

            var user = _userRepo.GetByEmail(dto.Email);
            if (user == null) return false;

            if (_collabRepo.Exists(dto.NoteId, user.Id))
                return true;

            _collabRepo.Add(new Collaborator
            {
                CollaboratorId = Guid.NewGuid(),
                NoteId = dto.NoteId,
                UserId = user.Id
            });

            return true;
        }

        public bool Remove(CollaboratorActionDTO dto, Guid ownerUserId)
        {
            var note = _noteRepo.GetById(dto.NoteId, ownerUserId);
            if (note == null) return false;

            var user = _userRepo.GetByEmail(dto.Email);
            if (user == null) return false;

            var collaborator = _collabRepo.Get(dto.NoteId, user.Id);
            if (collaborator == null) return false;

            _collabRepo.Remove(collaborator);
            return true;
        }
    }
}
