
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_Layer.Entities
{
    public class Label
    {
        public Guid LabelId { get; set; }

        public string Name { get; set; }

        public Guid UserId { get; set; }

        public User User { get; set; }

        public ICollection<NoteLabel> NoteLabels { get; set; }
    }
}
