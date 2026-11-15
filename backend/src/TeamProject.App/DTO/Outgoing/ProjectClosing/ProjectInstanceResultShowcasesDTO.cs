namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public record ProjectInstanceResultShowcasesDTO
    {
        /// <summary>
        /// Опубликовано на витрине лучших проектов ОП
        /// </summary>
        public bool EducationalProgramShowcase { get; init; }

        /// <summary>
        /// Опубликовано на витрине лучших проектов ЦК
        /// </summary>
        public bool DigitalChairShowcase { get; init; }

        /// <summary>
        /// Опубликовано на витрине лучших проектов УрФУ
        /// </summary>
        public bool UnivercityShowcase { get; init; }

        /// <summary>
        /// Опубликовано на витрине примеров лучших проектов
        /// </summary>
        public bool ExamplesShowcase { get; init; }

        /// <summary>
        /// Опубликовано на витрине проектов для студентов
        /// </summary>
        public bool ForStudentsShowcase { get; init; }
    }
}
