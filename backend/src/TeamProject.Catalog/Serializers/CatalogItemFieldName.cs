namespace TeamProject.Catalog.Serializers
{
    internal static class CatalogItemFieldName
    {
        public const string ID = "id";
        public const string IS_ACTIVE = "isActive";
        public const string EDU_YEAR = "eduYear";
        public const string EDU_TERM = "eduTerm";
        public const string TITLE = "title";
        public const string SHORT_TITLES = "shortTitles";
        public const string TITLES_FOR_DIPLOMA = "titlesForDiploma";
        public const string PASSPORT_NUMBER = "passportNumber";
        public const string DESCRIPTION = "description";
        public const string PROJECT_ID = "projectId";
        public const string PROJECT_KIND = "projectKind";
        public const string INSTANCE_NUMBER = "instanceNumber";
        public const string CUSTOMER_ORG_ID = "customerOrganizationId";
        public const string CUSTOMER_ORG_NAME = "customerOrganizationName";
        public const string NUMBER_OF_ITERATIONS = "numberOfIterations";
        public const string NUMBER_OF_STUDENTS = "numberOfStudents";
        public const string MAIN_PROGRAM_HEAD = "mainProgramHead";
        public const string MAIN_CURATOR = "mainCurator";
        public const string ADDITIONAL_CURATORS = "additionalCurators";
        public const string STUDENTS = "students";
        public const string PROGRAM_IDS = "programIds";

        public const string USER_GUIDS = "userGuids";

        public const string PERSON_NAME = "fullname";
        public const string PERSON_AVATAR_URL = "avatarUrl";

        public const string CURATOR_IS_EXTERNAL = "isExternal";
        public const string STUDENT_ROLE = "role";

        public static string MapName(string name)
        {
            return name switch
            {
                TITLE => $"{TITLE}.keyword",
                _ => name,
            };
        }
    }
}
