namespace TeamProject.Core.Domain.Contracts
{
    public interface IEntityWithGrainFactory
    {
        /// <summary>
        /// Внедрить в сущность фабрику "зерен" Orleans
        /// </summary>
        void InjectGrainFactory(IGrainFactory grainFactory);
    }
}
