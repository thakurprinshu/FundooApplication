using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer
{
    public interface ILabelService
    {
        LabelResponseDTO Create(CreateLabelDTO dto, Guid userId);
        IEnumerable<LabelResponseDTO> GetAll(Guid userId);
        bool Delete(Guid labelId, Guid userId);
    }
}
