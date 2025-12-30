using Model_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Layer.Entities
{
    public class Collaborator
    {
        public Guid CollaboratorId { get; set; }

        public Guid NoteId { get; set; }
        public Note Note { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}
