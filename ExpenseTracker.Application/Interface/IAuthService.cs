using ExpenseTracker.Application.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Interface
{
    public interface IAuthService
    {
        Task Register(RegisterDTO dto);
        Task<LoginResponseDto> Login(LoginDTO dto);   
    }
}
