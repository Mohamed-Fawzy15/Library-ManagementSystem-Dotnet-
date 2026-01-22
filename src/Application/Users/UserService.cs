using library_managemnet_system.src.Application.Users.DTO;
using library_managemnet_system.src.Data;
using library_managemnet_system.src.Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using library_managemnet_system.src.Application.utils;


namespace library_managemnet_system.src.Application.Users
{
    public class UserService : IUserService
    {
		// the private variabel should start with underscore
		private readonly LibraryDbContext _context;
		private readonly HashPassword _hashPassword;
        private readonly JwtService _jwtService;

        public UserService(LibraryDbContext context, JwtService jwtService) 
        {
            _context = context;
            _hashPassword = new HashPassword();
            _jwtService = jwtService;
        }

        public async Task<UserResponseDTO> Register(RegisterDTO registerDto) 
        {
          
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == registerDto.Email);

            if(existingUser != null)
            {
                throw new Exception("Email is already registered");
            }

			if (registerDto.Password != registerDto.ConfirmPassword)
			{
				throw new Exception("password and confirm password is not match");
			}


			var hashedPassword = _hashPassword.Hash(registerDto.Password);

            var user = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = hashedPassword,
                Role = registerDto.Role ?? "Member"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserResponseDTO { Id = user.Id, Name = user.Name, Email = user.Email, Role = user.Role };

        }

        public async Task<UserResponseDTO> Login(LoginDTO loginDTO)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDTO.Email);

            if(user == null)
            {
                throw new Exception("Invalid email or password");
            }

            if(!_hashPassword.Verify(loginDTO.Password, user.Password))
            {
                throw new Exception("Invalid email or password");

			}

            var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role);
            return new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                Token = token
			};
			
        }

        public async Task<bool> Logout(int userId) 
        {
            var user = await _context.Users.FindAsync(userId);

            if(user == null)
            {
                return false;
            }

            return true;
        }

    }
}
