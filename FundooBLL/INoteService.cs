using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer
{
    public interface INoteService
    {
        NoteResponseDTO Create(CreateNoteDTO dto, Guid userId);
        IEnumerable<NoteResponseDTO> GetAll(Guid userId);
        NoteResponseDTO GetById(Guid noteId, Guid userId);

        bool MoveToTrash(Guid noteId, Guid userId);
        bool Restore(Guid noteId, Guid userId);
        bool DeletePermanent(Guid noteId, Guid userId);

        bool Archive(Guid noteId, Guid userId);
        bool Unarchive(Guid noteId, Guid userId);

        bool Pin(Guid noteId, Guid userId);
        bool Unpin(Guid noteId, Guid userId);

        bool ChangeColor(Guid noteId, Guid userId, string color);
    }

}
