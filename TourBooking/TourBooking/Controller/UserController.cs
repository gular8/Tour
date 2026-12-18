using Service.Services;
using Service.Services.IServices;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Helpers.Validations;
using Service.Helpers.Inputs;

namespace TourBooking.Controller
{
    public class UserController
    {
        private readonly IUserService _userService;

        public UserController()
        {
            _userService = new UserService();
        }

        public void Register()
        {
            try
            {
                Messages.RegistrationTitle.WriteTitle();

                string fullName;
                string email;
                string password;
                string confirmPassword;

                // FullName validation
                while (true)
                {
                    fullName = InputHelper.ReadRequiredString(
                        Messages.EnterFullName,
                        Messages.EmptyFullName);

                    if (ValidationHelper.IsValidFullName(fullName))
                        break;

                    Messages.InvalidFullName.WriteError();
                }

                // Email validation
                while (true)
                {
                    email = InputHelper.ReadRequiredString(
                        Messages.EnterEmail,
                        Messages.EmptyEmail);

                    if (!ValidationHelper.IsValidEmail(email))
                    {
                        Messages.InvalidEmail.WriteError();
                        continue;
                    }

                    if (_userService.IsEmailTaken(email))
                    {
                        Messages.EmailAlreadyExists.WriteError();
                        continue;
                    }

                    break;
                }

                // Password validation
                while (true)
                {
                    password = InputHelper.ReadPassword(
                        Messages.EnterPassword,
                        Messages.EmptyPassword);

                    if (ValidationHelper.IsValidPassword(password))
                        break;

                    Messages.InvalidPassword.WriteError();
                }

                // ConfirmPassword validation
                while (true)
                {
                    confirmPassword = InputHelper.ReadPassword(
                        Messages.EnterConfirmPassword,
                        Messages.EmptyConfirmPassword);

                    if (password == confirmPassword)
                        break;

                    Messages.PasswordsDoNotMatch.WriteError();
                }

                _userService.Register(
                    fullName,
                    email,
                    password,
                    confirmPassword);

                Messages.RegistrationSuccessful.WriteSuccess();
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
            }
            catch (ValidationException ex)
            {
                ex.Message.WriteError();
            }
            catch (AlreadyExistsException ex)
            {
                ex.Message.WriteError();
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
            }
        }

        public bool Login()
        {
            try
            {
                Messages.LoginTitle.WriteTitle();

                while (true)
                {
                    string email = InputHelper.ReadRequiredString(
                        Messages.EnterEmail,
                        Messages.InvalidCredentials);

                    string password = InputHelper.ReadPassword(
                        Messages.EnterPassword,
                        Messages.InvalidCredentials);

                    try
                    {
                        _userService.Login(email, password);

                        Messages.LoginSuccessful.WriteSuccess();

                        return true;
                    }
                    catch (AuthenticationException ex)
                    {
                        ex.Message.WriteError();

                        if (!InputHelper.ReadConfirmation(
                            Messages.ConfirmLoginRetry))
                        {
                            return false;
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Messages.OperationCancelled.WriteWarning();
                return false;
            }
            catch (Exception)
            {
                Messages.UnexpectedError.WriteError();
                return false;
            }
        }
    }
}