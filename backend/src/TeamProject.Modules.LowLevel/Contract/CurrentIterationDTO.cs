namespace TeamProject.Modules.LowLevel.Contract
{
    public record CurrentIterationDTO(string Title, DateOnly Beginning, DateOnly Ending, int TaskCount);
}
