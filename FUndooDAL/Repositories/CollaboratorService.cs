using Data_Access_Layer.Context;
using Model_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories
{
    public class CollaboratorRepository : ICollaboratorRepository
    {
        private readonly FundooContext _context;

        public CollaboratorRepository(FundooContext context)
        {
            _context = context;
        }

        public void Add(Collaborator collaborator)
        {
            _context.Collaborators.Add(collaborator);
            _context.SaveChanges();
        }

        public void Remove(Collaborator collaborator)
        {
            _context.Collaborators.Remove(collaborator);
            _context.SaveChanges();
        }

        public Collaborator Get(Guid noteId, Guid userId)
        {
            return _context.Collaborators
                .FirstOrDefault(c => c.NoteId == noteId && c.UserId == userId);
        }

        public bool Exists(Guid noteId, Guid userId)
        {
            return _context.Collaborators
                .Any(c => c.NoteId == noteId && c.UserId == userId);
        }
    }
}
