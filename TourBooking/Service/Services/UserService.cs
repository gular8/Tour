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

        public void Register(
            string? fullName,
            string? email,
            string? password,
            string? confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ValidationException(Messages.EmptyFullName);

            fullName = fullName.Trim();

            if (!ValidationHelper.IsValidFullName(fullName))
                throw new ValidationException(Messages.InvalidFullName);

            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException(Messages.EmptyEmail);

            email = email.Trim().ToLowerInvariant();

            if (!ValidationHelper.IsValidEmail(email))
                throw new ValidationException(Messages.InvalidEmail);

            if (IsEmailTaken(email))
                throw new AlreadyExistsException(Messages.EmailAlreadyExists);

            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException(Messages.EmptyPassword);

            if (!ValidationHelper.IsValidPassword(password))
                throw new ValidationException(Messages.InvalidPassword);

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
                PasswordHash = PasswordHelper.HashPassword(password)
            };

            _userRepository.Add(user);
        }

        public void Login(string? email, string? password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
                throw new AuthenticationException(
                    Messages.InvalidCredentials);

            email = email.Trim().ToLowerInvariant();

            var user = _userRepository.GetAll()
                .FirstOrDefault(u =>
                    u.Email.Trim().ToLowerInvariant() == email);

            if (user == null)
                throw new AuthenticationException(
                    Messages.InvalidCredentials);

            bool isPasswordCorrect =
                PasswordHelper.VerifyPassword(
                    password, user.PasswordHash);

            if (!isPasswordCorrect)
                throw new AuthenticationException(
                    Messages.InvalidCredentials);
        }

        public bool IsEmailTaken(string email)
        {
            email = email.Trim().ToLowerInvariant();

            return _userRepository.GetAll()
                .Any(u => u.Email.Trim().ToLowerInvariant() == email);
        }
    }
}