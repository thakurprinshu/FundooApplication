using Model_Layer.Entities;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Layer.Entities
{
    public class Note
    {
        [Key]
        public Guid NoteId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsPinned { get; set; }
        public bool IsArchived { get; set; }
        public bool IsTrashed { get; set; }

        public string Color { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }
        public User User { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<NoteLabel> NoteLabels { get; set; }
        public ICollection<Collaborator> Collaborators { get; set; }
    }
}

