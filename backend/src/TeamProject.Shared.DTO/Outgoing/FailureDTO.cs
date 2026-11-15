namespace TeamProject.Shared.DTO.Outgoing
{
    public class FailureDTO
    {
        public FailureDTO(params string[] errors)
        {
            Errors = errors;
        }

        public FailureDTO(IEnumerable<string> errors)
        {
            Errors = errors;
        }

        public string Message => string.Join(";\n", Errors);

        public IEnumerable<string> Errors { get; }
    }
}
