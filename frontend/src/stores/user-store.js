import { defineStore } from 'pinia';
import { ref } from 'vue';

import datasource from '../services/datasource';
import eventBus, { USER_PROFILE_CHANGED } from '../services/event-bus';
import toaster from '../services/toaster';

export const useUserStore = defineStore('user', () => {
    /**
     * Данные пользователя
     */
    const user = ref({
        id: null,
        person: {
            fullname: null,
            photo: null,
        },
        contacts: {
            email: null,
            phone: null,
        },
        roles: {
            isAdmin: false,
            isCurator: false,
            isExpert: false,
            isExternal: false,
            isProgramHead: false,
            isStudent: false,
        },
        flags: {
            isInvitationToTelegramBotShown: true,
            isVideoInstructionsShown: false,
        },
    });

    /**
     * Пользователь является администратором сервиса (заместителем проректора по проектному обучению)
     */
    const isAdmin = ref(false);

    /**
     * Пользователь является руководителем хотя бы одной из образовательных программ
     */
    const isHeadOfAnyProgram = ref(false);

    /**
     * Получить с сервера сведения о пользователе
     */
    async function load() {
        try {
            const responseData = await datasource.getUserProfile();

            user.value = responseData;
            isAdmin.value = responseData.roles.isAdmin;
            isHeadOfAnyProgram.value = responseData.roles.isProgramHead;
        }
        catch {
            toaster.error('Вы не участвуете в проектах');
        }
    }

    /**
     * Закрыть всплывающее объявление
     */
    async function closeAdvert() {
        try {
            user.value.flags.isVideoInstructionsShown = false;
        }
        catch (e) {
            console.error(e);
        }

        try {
            await datasource.closeAdvert();
        }
        catch (e) {
            toaster.error('Не удалось сохранить пользовательские настройки');
            console.log(e);
        }
    }

    eventBus.on(USER_PROFILE_CHANGED, function (eventData) {
        user.value.person.photo = eventData.avatarUrl;
        user.value.contacts.email = eventData.emailAddress;
        user.value.contacts.phone = eventData.phoneNumber;
    });

    return { user, isAdmin, isHeadOfAnyProgram, load, closeAdvert }
})