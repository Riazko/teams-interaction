using System.Security.Cryptography;
using System.Text;
using TeamProject.Domain.Grains.Contract.Features.SystemUsers;
using TeamProject.Modules.Users.Storage;

namespace TeamProject.Modules.Users.Grains.SystemUser
{
    internal class SystemUserGrain(
        [PersistentState(nameof(SystemUserState), UsersGrainStorage.NAME)] IPersistentState<SystemUserState> grainState) : Grain, ISystemUserGrain
    {
        public Task<bool> ValidatePassword(string password)
        {
            bool isValid = false;

            if (grainState.RecordExists)
            {
                isValid = grainState.State.PasswordHash.Equals(GetPasswordHash(password), StringComparison.Ordinal);
            }

            return Task.FromResult(isValid);
        }

        public async Task SetPassword(string password)
        {
            grainState.State.PasswordHash = GetPasswordHash(password);

            await grainState.WriteStateAsync();
        }

        public async Task DeleteSystemUser(string username)
        {
            await grainState.ClearStateAsync();
        }

        /// <summary>
        /// Соль для пароля
        /// </summary>
        private const string SALT = "mBR5J8loaLowBn5th9UP1zxe7bW8QuutLtqVIbnThl1mTMHJpKRehmj8588p";

        /// <summary>
        /// Хэширование заданного пароля
        /// </summary>
        private static string GetPasswordHash(string password)
        {
            var saltBytes = Encoding.UTF8.GetBytes(SALT);
            var passwordBytes = Encoding.UTF8.GetBytes(password);

            var saltedPassword = new byte[saltBytes.Length + passwordBytes.Length];
            saltBytes.CopyTo(saltedPassword, 0);
            passwordBytes.CopyTo(saltedPassword, saltBytes.Length);

            return Convert.ToHexString(SHA512.HashData(saltedPassword));
        }
    }
}
