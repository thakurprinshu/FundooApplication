using Data_Access_Layer.Context;
using Model_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly FundooContext _context;

        public NoteRepository(FundooContext context)
        {
            _context = context;
        }

        public Note Add(Note note)
        {
            _context.Notes.Add(note);
            _context.SaveChanges();
            return note;
        }

        public IEnumerable<Note> GetAll(Guid userId)
        {
            return _context.Notes
                .Where(n => n.UserId == userId && !n.IsTrashed)
                .ToList();
        }

        public Note GetById(Guid noteId, Guid userId)
        {
            return _context.Notes
                .FirstOrDefault(n => n.NoteId == noteId && n.UserId == userId);
        }

        public Note Update(Note note)
        {
            _context.Notes.Update(note);
            _context.SaveChanges();
            return note;
        }

        public bool Delete(Note note)
        {
            _context.Notes.Remove(note);
            _context.SaveChanges();
            return true;
        }
    }

}
