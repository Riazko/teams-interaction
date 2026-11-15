namespace TeamProject.App.DTO.Outgoing.ProjectClosing
{
    public record ProjectInstanceResultPermissionsDTO
    {
        /// <summary>
        /// Можно сохранять форму
        /// </summary>
        public bool CanSave { get; set; }

        public bool CanSaveDocuments { get; set; }

        /// <summary>
        /// Есть возможность менять состояние флажка "Кандидат на витрину проектов"
        /// </summary>
        public bool CanChangeIsCandidateForPublishing { get; set; }

        /// <summary>
        /// Можно одобрить к публикации (и отправить следующему согласующему на проверку)
        /// </summary>
        public bool CanSendForApproval { get; set; }
    }
}
