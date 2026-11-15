ALTER TABLE "pe_iteration" ADD "results_folder_id" uuid NULL;
ALTER TABLE "pe_iteration" ADD "attachments_folder_id" uuid NULL;
ALTER TABLE "pe_iteration" ADD CONSTRAINT "pe_iteration_fk_results_folder" FOREIGN KEY ("results_folder_id") REFERENCES "pe_document"("id");
ALTER TABLE "pe_iteration" ADD CONSTRAINT "pe_iteration_fk_attachments_folder" FOREIGN KEY ("attachments_folder_id") REFERENCES "pe_document"("id");