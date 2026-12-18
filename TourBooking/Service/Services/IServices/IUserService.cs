namespace Service.Services.IServices
{
    public interface IUserService
    {
        void Register(
            string? fullName,
            string? email,
            string? password,
            string? confirmPassword);

        void Login(
            string? email,
            string? password);
        bool IsEmailTaken(string email);
    }
}