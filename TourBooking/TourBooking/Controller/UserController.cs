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


        // ================= REGISTER =================

        public void Register()
        {
            try
            {
                Messages.RegistrationTitle.WriteTitle();

                // FullName validation
                string fullName = InputHelper.ReadValidatedString(Messages.EnterFullName,ValidationHelper.ValidateFullName);

                // Email validation and uniqueness
                string email;

                while (true)
                {
                    email = InputHelper.ReadValidatedString(Messages.EnterEmail,
                        ValidationHelper.ValidateEmail);

                    if (_userService.IsEmailTaken(email))
                    {
                        Messages.EmailAlreadyExists.WriteError();
                        continue;
                    }

                    break;
                }

                // Password validation
                string password = InputHelper.ReadValidatedPassword(Messages.EnterPassword);

                // ConfirmPassword validation
                string confirmPassword;

                while (true)
                {
                    confirmPassword = InputHelper.ReadPassword(Messages.EnterConfirmPassword,Messages.EmptyConfirmPassword);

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


        // ================= LOGIN =================

        public bool Login()
        {
            try
            {
                Messages.LoginTitle.WriteTitle();

                while (true)
                {
                    // Email validation
                    string email = InputHelper.ReadValidatedString(Messages.EnterEmail,
                        ValidationHelper.ValidateEmail);

                    // Password validation
                    string password = InputHelper.ReadValidatedPassword(Messages.EnterPassword);

                    try
                    {
                        _userService.Login(email, password);

                        Messages.LoginSuccessful.WriteSuccess();

                        return true;
                    }
                    catch (AuthenticationException ex)
                    {
                        ex.Message.WriteError();

                        if (!InputHelper.ReadConfirmation(Messages.ConfirmLoginRetry))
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
            catch (ValidationException ex)
            {
                ex.Message.WriteError();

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