namespace TeamProject.Core.Domain.Auth
{
    /// <summary>
    /// Учетная запись для аутентификации подключающихся сторонних информационных систем
    /// </summary>
    public interface ISystemUser
    {
        public string Name { get; }
    }
}
