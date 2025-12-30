using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Model_Layer.DTOs
{
    public class CollaboratorActionDTO
    {
        public Guid NoteId { get; set; }
        public string Email { get; set; }
    }
}
