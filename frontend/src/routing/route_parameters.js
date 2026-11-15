/**
 * Шаблон параметра с типом GUID для использования в регулярках и путях для vue-router
 */
const PATTERN_GUID = '[0-9a-f]{8}-[0-9a-f]{4}-[1-5][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}';

/**
 * Имя параметра с идентификатором рабочего пространства для команды экземпляра проекта
 */
const PARAMETER_NAME_WORKSPACE_ID = 'workspaceId';

/**
 * Имя параметра с идентификатором задачи
 */
const PARAMETER_NAME_TASK_ID = 'taskId';

/**
 * Имя параметра с идентификатором задачи
 */
const PARAMETER_NAME_MEETING_ID = 'meetingId';

/**
 * Имя параметра с идентификатором итерации
 */
const PARAMETER_NAME_ITERATION_ID = 'iterationId';

/**
 * Имя параметра с идентификатором родительской папки документа
 */
const PARAMETER_NAME_DIRECTORY_ID = 'directoryId';

export {
    PATTERN_GUID,
    PARAMETER_NAME_WORKSPACE_ID,
    PARAMETER_NAME_ITERATION_ID,
    PARAMETER_NAME_TASK_ID,
    PARAMETER_NAME_MEETING_ID,
    PARAMETER_NAME_DIRECTORY_ID,
};