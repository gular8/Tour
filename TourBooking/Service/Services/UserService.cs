using Domain.Models;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Validations;
using Service.Helpers.Security;

namespace Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService()
        {
            _userRepository = new UserRepository();
        }


        // ================= REGISTER =================

        public void Register(
            string? fullName,
            string? email,
            string? password,
            string? confirmPassword)
        {
            ValidationHelper.ValidateFullName(fullName);

            fullName = fullName!.Trim();

            ValidationHelper.ValidateEmail(email);

            email = email!.Trim().ToLowerInvariant();

            if (IsEmailTaken(email))
                throw new AlreadyExistsException(
                    Messages.EmailAlreadyExists);

            ValidationHelper.ValidatePassword(password);

            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new ValidationException(
                    Messages.EmptyConfirmPassword);

            if (password != confirmPassword)
                throw new ValidationException(
                    Messages.PasswordsDoNotMatch);

            User user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = PasswordHelper.HashPassword(password!)
            };

            _userRepository.Add(user);
        }


        // ================= LOGIN =================

        public void Login(string? email, string? password)
        {
            ValidationHelper.ValidateEmail(email);

            email = email!.Trim().ToLowerInvariant();

            ValidationHelper.ValidatePassword(password);

            var user = _userRepository.GetAll()
                .FirstOrDefault(u =>
                    u.Email.Trim().ToLowerInvariant() == email);

            if (user == null)
                throw new AuthenticationException(
                    Messages.InvalidCredentials);

            bool isPasswordCorrect =
                PasswordHelper.VerifyPassword(
                    password!, user.PasswordHash);

            if (!isPasswordCorrect)
                throw new AuthenticationException(
                    Messages.InvalidCredentials);
        }


        // ================= EMAIL UNIQUENESS =================

        public bool IsEmailTaken(string email)
        {
            email = email.Trim().ToLowerInvariant();

            return _userRepository.GetAll()
                .Any(u =>
                    u.Email.Trim().ToLowerInvariant() == email);
        }
    }
}