using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer
{
    public interface ICollaboratorService
    {
        bool Add(CollaboratorActionDTO dto, Guid ownerUserId);
        bool Remove(CollaboratorActionDTO dto, Guid ownerUserId);
    }
}
