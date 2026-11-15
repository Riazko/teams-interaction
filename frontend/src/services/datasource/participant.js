import axiosInstance from './common/axios_instance';
import { URL_PART_PARTICIPANTS } from './common/url_part';

export default {
    /**
     * Изменить роль участника
     * @param {Number} participantId Идентификатор участника
     * @param {String} newRole Назначаемая роль
     */
    updateRoleForParticipant: async function (participantId, newRole) {
        const response = await axiosInstance.put(`/v2/${URL_PART_PARTICIPANTS}/${participantId}/role`, {
            role: newRole ? newRole : null,
        });
        return response.data;
    },

    /**
     * Изменить компетентностную роль участника
     * @param {Number} participantId Идентификатор участника
     * @param {String} newRole Назначаемая компетентностная роль
     */
    updateCompetencyBasedRoleForParticipant: async function (participantId, newRole) {
        const response = await axiosInstance.put(`/v2/${URL_PART_PARTICIPANTS}/${participantId}/competency-based-role`, {
            role: newRole ? newRole : null,
        });
        return response.data;
    },
};