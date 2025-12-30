using Model_Layer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business_Logic_Layer
{
    public interface IUserServices
    {
        RegisterResponseDTO Register(RegisterRequestDTO dto);
        LoginResponseDTO Login(LoginRequestDTO dto);

        List<UserResponseDTO> GetAllUsers();
        UserResponseDTO GetUserById(Guid id);
        bool DeleteUser(Guid id);
        bool ForgotPassword(string email);
        bool ResetPassword(string token, string newPassword, string confirmPassword);

    }
}
