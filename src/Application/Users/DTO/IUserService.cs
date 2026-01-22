namespace library_managemnet_system.src.Application.Users.DTO
{
    public interface IUserService
    {

        Task<UserResponseDTO> Register(RegisterDTO registerDto);
        Task<UserResponseDTO> Login(LoginDTO loginDto);
        Task<bool> Logout(int userId);
	}
}
