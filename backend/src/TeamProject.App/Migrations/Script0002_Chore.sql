/*
Удаление неактуальных таблиц (устаревших или не используемых)
*/

DROP TABLE IF EXISTS "bkp_main_brslog";
DROP TABLE IF EXISTS "bkp_main_curatoriterscore";
DROP TABLE IF EXISTS "bkp__project_instance_result";
DROP TABLE IF EXISTS "document_file";
DROP TABLE IF EXISTS "document_folder";
DROP TABLE IF EXISTS "feature_flag";
DROP TABLE IF EXISTS "main_brslog";
DROP TABLE IF EXISTS "main_curatoriterscore";
DROP TABLE IF EXISTS "orleans_migration_state";
DROP TABLE IF EXISTS "period";
DROP TABLE IF EXISTS "project_instance_result";
DROP TABLE IF EXISTS "tg_secret";
DROP TABLE IF EXISTS "user_action_log";
DROP TABLE IF EXISTS "user_emulation";
DROP TABLE IF EXISTS "user_extra_data";
DROP TABLE IF EXISTS "user_system";
DROP TABLE IF EXISTS "video";

/*
Удаление неактуальных столбцов (устаревших или не используемых)
*/

ALTER TABLE "pe_document"      DROP COLUMN IF EXISTS "bkp_project_id";
ALTER TABLE "pe_message"       DROP COLUMN IF EXISTS "bkp_project_id";
ALTER TABLE "pe_message"       DROP COLUMN IF EXISTS "bkp_parent_id";
ALTER TABLE "pe_message"       DROP COLUMN IF EXISTS "bkp_id";
ALTER TABLE "project_instance" DROP COLUMN IF EXISTS "root_folder_id";
ALTER TABLE "project_instance" DROP COLUMN IF EXISTS "results_folder_id";
