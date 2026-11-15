
const getProjectProps = function ({params}) {
    const projectId = Number.parseInt(params.project_id, 10) || 0;
    return {
        projectId,
        project_id: projectId,
    }
};

const getProjectTaskProps = function ({params}) {
    const projectId = Number.parseInt(params.project_id, 10) || 0;
    const taskId = Number.parseInt(params.task_id, 10) || 0;

    return {
        projectId: projectId,
        taskId: taskId,
    }
};

const getProjectDocsProps = function ({params}) {
    const projectId = Number.parseInt(params.projectId, 10) || 0;
    const parentId = Number.parseInt(params.parent, 10) || 0;

    return {
        projectId: projectId,
        parentId: parentId,
    }
};

export {
    getProjectProps,
    getProjectTaskProps,
    getProjectDocsProps,
}