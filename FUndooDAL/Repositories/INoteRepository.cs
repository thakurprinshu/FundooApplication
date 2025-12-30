using Model_Layer.DTOs;
using Model_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories
{
    public interface INoteRepository
    {
            Note Add(Note note);
            IEnumerable<Note> GetAll(Guid userId);
            Note GetById(Guid noteId, Guid userId);
            Note Update(Note note);
            bool Delete(Note note);

    }
}
