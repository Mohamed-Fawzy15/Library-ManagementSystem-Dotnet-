namespace library_managemnet_system.src.Application.utils
{
    public class HashPassword
    {
        public string Hash(string password)
        {
            return Convert.ToBase64String(
                System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(password)
                    )
                );
        }

        public bool Verify(string password, string hashedPassword)
        {
            var hashofInput = Hash(password);
            return hashofInput == hashedPassword;
		}
    }
}
