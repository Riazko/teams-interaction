namespace TeamProject.Presentation.WebApi.Endpoints.Example
{
    public class ExampleRequestDto
    {
        public bool RequiredBool { get; set; }

        public int RequiredInt { get; set; }

        public long RequiredLong { get; set; }

        public string RequiredString { get; set; } = null!;

        public bool? OptionalBool { get; set; }

        public int? OptionalInt { get; set; }

        public long? OptionalLong { get; set; }

        public string? OptionalString { get; set; } = null!;

        public IEnumerable<int> RequiredIntCollection { get; set; } = null!;

        public IEnumerable<int>? OptionalIntCollection { get; set; }

        //public ExampleRequestInnerDto Inner { get; set; } = null!;

        //public ExampleRequestInnerDto? NullableInner { get; set; }
    }

    public class ExampleRequestInnerDto
    {
        //public DateTime RequiredDateTime { get; set; }

        //public DateOnly RequiredDateOnly { get; set; }

        //public TimeOnly RequiredTimeOnly { get; set; }

        //public Guid RequiredGuid { get; set; }

        //public DateTime? OptionalDateTime { get; set; }

        //public DateOnly? OptionalDateOnly { get; set; }

        //public TimeOnly? OptionalTimeOnly { get; set; }

        //public Guid? OptionalGuid { get; set; }



    }
}
