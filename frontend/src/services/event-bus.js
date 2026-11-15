import mitt from 'mitt';

/**
 * Шина событий
 */
const emitter = mitt();

const USER_PROFILE_CHANGED = 'user-profile-changed';

const ITERATION_LIST_CHANGED_EVENT = 'iteration-list-changed';
const ITERATION_CREATED = 'iteration-created';
const ITERATION_CHANGED = 'iteration-changed';
const ITERATION_DELETED = 'iteration-deleted';

const ITERATION_RESULT_PUBLISHED = 'iteration-result-published';
const PROJECT_RESULT_PUBLISHED = 'project-result-published';

const TASK_LIST_CHANGED_EVENT = 'task-list-changed';

const MESSAGE_CREATED = 'message-created';
const MESSAGE_DELETED = 'message-deleted';

const USER_IMPERSONATION_CREATED = 'user-impersonation-created';
const USER_IMPERSONATION_CHANGED = 'user-impersonation-changed';
const USER_IMPERSONATION_DELETED = 'user-impersonation-deleted';

const MEETING_PARTICIPANTS_SELECTED = 'meeting-participants-selected';

const MEETING_DELETED = 'meeting-deleted';

const PERIOD_CREATED = 'period-created';
const PERIOD_CHANGED = 'period-changed';

const USER_ROLE_CHANGED = 'user-role-changed';

const PROJECT_STATE_CHANGED = 'project-state-changed';
const EXPERT_SCORE_CHANGED = 'expert-score-changed';

const STUDENT_SCORE_RETAKED = 'student-score-retaked';

/**
 * Событие: изменился список документов
 */
const DOCUMENT_LIST_CHANGED_EVENT = 'document-list-changed';

export default emitter;

export {
    USER_PROFILE_CHANGED,
    ITERATION_CREATED,
    ITERATION_CHANGED,
    ITERATION_DELETED,
    ITERATION_LIST_CHANGED_EVENT,
    ITERATION_RESULT_PUBLISHED,
    PROJECT_RESULT_PUBLISHED,
    TASK_LIST_CHANGED_EVENT,
    MESSAGE_CREATED,
    MESSAGE_DELETED,
    DOCUMENT_LIST_CHANGED_EVENT,
    USER_IMPERSONATION_CREATED,
    USER_IMPERSONATION_CHANGED,
    USER_IMPERSONATION_DELETED,
    MEETING_PARTICIPANTS_SELECTED,
    MEETING_DELETED,
    PERIOD_CREATED,
    PERIOD_CHANGED,
    USER_ROLE_CHANGED,
    PROJECT_STATE_CHANGED,
    EXPERT_SCORE_CHANGED,
    STUDENT_SCORE_RETAKED,
}