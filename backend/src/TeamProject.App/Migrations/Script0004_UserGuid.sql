/*
 * Добавление столбцов с идентификатором пользователя типа UUID
 */

/*
 * Прямая принадлежность к пользователю
 */
ALTER TABLE "notification"                          ADD "user_guid" uuid NULL; /* user_id         */
ALTER TABLE "pe_member"                             ADD "user_guid" uuid NULL; /* user_id         */
ALTER TABLE "project_instance_protection_invite"    ADD "user_guid" uuid NULL; /* invited_user_id */

/*
 * Авторство
 */
ALTER TABLE "feedback_from_student"                 ADD "creator_id" uuid NULL; /* user_id */
ALTER TABLE "pe_document"                           ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_estimation_curator2student"         ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_estimation_student2curator"         ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_estimation_student2student"         ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_event"                              ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_iteration"                          ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_message"                            ADD "creator_id" uuid NULL; /* created_by_id */
ALTER TABLE "pe_project"                            ADD "creator_guid" uuid NULL; /* creator_id         */ /* ПЕРЕИМЕНОВАТЬ */
ALTER TABLE "pe_task"                               ADD "creator_id" uuid NULL; /* created_by_id      */
ALTER TABLE "pe_task_attachment"                    ADD "creator_id" uuid NULL; /* created_by_id      */
ALTER TABLE "pe_task_comment"                       ADD "creator_id" uuid NULL; /* created_by_id      */
ALTER TABLE "pe_task_status_change"                 ADD "creator_id" uuid NULL; /* created_by_id      */
ALTER TABLE "project_instance_feedback_for_student" ADD "creator_id" uuid NULL; /* author_id          */
ALTER TABLE "project_instance_protection"           ADD "creator_id" uuid NULL; /* created_by_user_id */
ALTER TABLE "project_instance_protection_feedback"  ADD "creator_id" uuid NULL; /* user_id            */
ALTER TABLE "project_instance_protocol"             ADD "creator_id" uuid NULL; /* created_by_user_id */
ALTER TABLE "project_instance_publication"          ADD "creator_id" uuid NULL; /* user_id */
ALTER TABLE "subgroup_protocol"                     ADD "creator_id" uuid NULL; /* created_by_id */

/*
 * Прочие действия и роли
 */
ALTER TABLE "pe_iteration"                          ADD "publisher_id"   uuid NULL; /* published_by_id     */
ALTER TABLE "pe_project"                            ADD "curator_guid"   uuid NULL; /* curator_id          */ /* надо переименовать */
ALTER TABLE "program"                               ADD "manager_id"     uuid NULL; /* rop_user_id         */
ALTER TABLE "project_instance"                      ADD "ext_curator_id" uuid NULL; /* external_curator_id */ /* возможно, вообще удалить поле? */

/*
 * CSV поля со списком пользователей
 */
ALTER TABLE "pe_event" ADD "participant_ids"     uuid[] NOT NULL DEFAULT '{}'::uuid[]; /* participants          */
ALTER TABLE "program"  ADD "assistant_ids"       uuid[] NOT NULL DEFAULT '{}'::uuid[]; /* rop_deputy_user_ids   */
ALTER TABLE "showcase" ADD "program_manager_ids" uuid[] NOT NULL DEFAULT '{}'::uuid[]; /* program_head_user_ids */
