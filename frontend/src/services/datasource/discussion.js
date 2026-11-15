import axiosInstance from './common/axios_instance';
import { URL_PART_DISCUSSION_MESSAGES } from './common/url_part';

export default {
    /**
     * Удалить сообщение в обсуждениях
     */
    deleteDiscussionMessage: async function (messageId) {
        const response = await axiosInstance.delete(`/v2/${URL_PART_DISCUSSION_MESSAGES}/${messageId}`);
        return response.data;
    },
};