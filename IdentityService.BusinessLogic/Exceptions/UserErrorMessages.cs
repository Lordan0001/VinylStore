namespace IdentityService.BusinessLogic.Exceptions
{
    public static class UserErrorMessages
    {
        public static string UserNotFound(string id) => $"User with id '{id}' was not found.";
        public static string UserUpdateNotFound(string id) => $"User with Id '{id}' was not found.";
        public static string FailedToCreateUser(string errors) => $"Failed to create user: {errors}";
        public static string FailedToUpdateUser(string errors) => $"Failed to update user: {errors}";
        public static string FailedToDeleteUser(string errors) => $"Failed to delete user: {errors}";
        public static string UserDeletedSuccessfully(string id) => $"User with id '{id}' has been successfully deleted.";
        public static string FailedToLogin() => $"Please check email or password.";
        public static string FailedToRegister() => $"Registration Failed. Please check email or password.";
        public static string ExpiredRefreshToken() => $"Refresh token is expired.";


    }
}
