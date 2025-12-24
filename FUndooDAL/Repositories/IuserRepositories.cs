using FundooModel.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FundooModel.Entities;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repositories
{
    public interface IuserRepositories
    {
        User Add(User user);
        User GetById(Guid id);         
        User GetByEmail(string email);
        IEnumerable<User> GetAll();
        bool Delete(Guid id);           
    }
}
