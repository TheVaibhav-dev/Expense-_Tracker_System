using ExpenseTracker.Application.DTO;
using ExpenseTracker.Application.Interface;
using ExpenseTracker.Application.Security;
using ExpenseTracker.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseTracker.Application.Service
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<tblUser> _userRepo;
        private readonly IEmailService _emailService;
        private readonly IJwtService _jwtService;
        public AuthService(IGenericRepository<tblUser> userRepo, IEmailService emailService, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _emailService = emailService;
            _jwtService = jwtService;
        }
        public async Task Register(RegisterDTO dto)
        {
            var existingUser = await _userRepo.GetByEmailAsync(dto.Email);

            if (existingUser != null)
            {
                throw new Exception("Email already exists.");
            }
            var user = new tblUser
            {
                Id = Guid.NewGuid(),
                FullName = dto.Name,
                Email = dto.Email,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Datecreated = DateTime.Now,
                Role = "User",
                Idcreated = 1,
                IsActive = true
            };

            await _userRepo.AddAsync(user);

            _emailService.SendEmail(user.Email, user.FullName, dto.Password);
        }
        public async Task<LoginResponseDto> Login(LoginDTO dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null)
                return null;

            if (!PasswordHasher.Verify(dto.Password, user.PasswordHash))
                return null;

            var jwtToken = _jwtService.GenerateToken(user);
            var loginResponse = new LoginResponseDto
            {
                UserId = user.Id,
                Email = user.Email,
                Role = user.Role,
                Token = jwtToken
            };
            return loginResponse;
        }
    }
}
