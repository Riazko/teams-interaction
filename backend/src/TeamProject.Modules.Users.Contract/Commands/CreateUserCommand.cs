using TeamProject.Domain.ValueObjects.Shared;
using TeamProject.Domain.ValueObjects.User;

namespace TeamProject.Modules.Users.Contract.Commands
{
    /// <summary>
    /// Создать нового пользователя
    /// </summary>
    /// <param name="Id">GUID пользователя</param>
    /// <param name="Account">Имя учетной записи (SAMAccountName из Active Directory)</param>
    /// <param name="FullName">ФИО</param>
    /// <param name="TeacherKey">Идентификатор преподавателя из РУНП (если пользователь там есть)</param>
    public record CreateUserCommand(UserGuid Id, AccountName Account, string FullName, TeacherKey? TeacherKey = null, EmailAddress? EmailAddress = null, PhoneNumber? PhoneNumber = null, bool IsExternal = false);
}
