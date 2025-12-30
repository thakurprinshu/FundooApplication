using Model_Layer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories
{
    public interface ICollaboratorRepository
    {
        void Add(Collaborator collaborator);
        void Remove(Collaborator collaborator);
        Collaborator Get(Guid noteId, Guid userId);
        bool Exists(Guid noteId, Guid userId);
    }
}
