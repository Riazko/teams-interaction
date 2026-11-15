import { createApp } from 'vue';
import { createRouter, createWebHashHistory } from 'vue-router';
import { createPinia } from 'pinia';
import { createVfm, useModal } from 'vue-final-modal';
import tooltip from './directives/tooltip';
import Keycloak from 'keycloak-js';
import { FontAwesomeIcon } from '@fortawesome/vue-fontawesome';
import { library } from '@fortawesome/fontawesome-svg-core';
import {
    faPlus, faPowerOff, faCalendarAlt, faCheck, faTachometerAlt, faThumbtack, faUsers, faListUl, faFileAlt, faComments, faStar,
    faCog, faSignOutAlt, faFilePdf, faFolder, faLongArrowAltLeft, faFileWord, faFileExcel, faFile, faTrash, faSave, faClock, faPaperclip, faArrowRight, faBars,
    faTimes, faFileImage, faCertificate, faFileExport, faLock, faLockOpen, faFolderPlus, faCopy, faShare, faCloudUploadAlt, faAngleDown, faAngleRight,
    faUserCog, faTheaterMasks, faCogs, faEdit, faUserCheck, faSync,
} from '@fortawesome/free-solid-svg-icons';
import { faCheckSquare as farCheckSquare, faSquare as farSquare } from '@fortawesome/free-regular-svg-icons'
library.add(farCheckSquare)
import Toast, { POSITION } from 'vue-toastification';
import App from './app.vue';
import tracker from './services/tracker';
import routes from './routing/routes';
import { keycloakUrl, keycloakRealm, keycloakClientId } from './constants/config';

import DatePicker from './components/shared/datepicker.vue';
import TimePicker from './components/shared/timepicker.vue';

import Vue3Sanitize from 'vue-3-sanitize'

import './styles/main.less';

library.add(
    faPlus, faPowerOff, faCalendarAlt, faCheck, faTachometerAlt, faThumbtack, faUsers, faListUl, faFileAlt, faComments, faStar,
    faCog, faSignOutAlt, faFilePdf, faFolder, faLongArrowAltLeft, faFileWord, faFileExcel, faFile, faTrash, faSave, faClock, faPaperclip, faArrowRight, faBars,
    faTimes, faFileImage, faCertificate, faFileExport, faLock, faLockOpen, faFolderPlus, faCopy, faShare, faCloudUploadAlt, faAngleDown, faAngleRight,
    faUserCog, faTheaterMasks, faCogs, faEdit, faUserCheck, faSync,
    farSquare, farCheckSquare,
);

const keycloak = new Keycloak({
    url: keycloakUrl,
    realm: keycloakRealm,
    clientId: keycloakClientId,
});

/**
 * Контейнер для приложения
 */
const appContainer = document.getElementById('app');

/**
 * Запуск приложения VUE
 * @param {Element} container 
 */
const startVueApp = function (container) {
    const router = createRouter({
        history: createWebHashHistory(),
        routes,
    });

    const app = createApp(App);

    app.config.globalProperties.$isModalOpened = false;

    router.beforeEach(function () {
        if (app.config.globalProperties.$isModalOpened) {
            return false;
        } else {
            return;
        }
    });

    app.use(router);
    app.use(createPinia());
    app.use(createVfm());
    app.use(Vue3Sanitize)
    app.use(Toast, {
        position: POSITION.TOP_RIGHT,
        timeout: 2000,
        newestOnTop: true,
        icon: false,
        closeButton: false,
        draggable: false,
        pauseOnFocusLoss: false,
        pauseOnHover: true,
        closeOnClick: false,
        hideProgressBar: true,
    });

    app.directive('tooltip', tooltip);

    app.component('font-awesome-icon', FontAwesomeIcon);
    app.component('datepicker', DatePicker);
    app.component('timepicker', TimePicker);

    // Плагин, обеспечивающий доступ к экземпляру Keycloak в любом компоненте Vue приложения
    app.use({
        install: function (app) {
            app.config.globalProperties.$keycloak = keycloak;
        },
    });

    app.use({
        install: function (app) {
            app.config.globalProperties.$modals = {
                open: function (modalComponent, modalComponentProps) {
                    const { open } = useModal({
                        component: modalComponent,
                        //attrs: modalComponentProps,
                        attrs: {
                            ...modalComponentProps,
                            onOpened: function () {
                                app.config.globalProperties.$isModalOpened = true;
                            },
                            onClosed: function () {
                                app.config.globalProperties.$isModalOpened = false;
                            },
                        },
                    });

                    open();
                },
            };
        },
    });

    app.mount(container);
};

/**
 * Отображение в заданном элементе сообщения об ошибке аутентификации пользователя
 * @param {Element} container 
 */
const showAuthenticationFailedMessage = function (container) {
    const alert = document.createElement('div');
    alert.classList.add('alert');
    alert.classList.add('alert-danger');
    alert.classList.add('text-center');
    alert.style.width = '400px';
    alert.style.margin = '20px auto';

    const alertHeader = document.createElement('h1');
    alertHeader.style.margin = 0;
    alertHeader.innerText = 'Ошибка!';
    alert.appendChild(alertHeader);

    const alertMessage = document.createElement('p');
    alertMessage.innerText = 'Не удалось выполнить аутентификацию';
    alert.appendChild(alertMessage);

    container.appendChild(alert);
};

// аутентификация и запуск приложения
keycloak
    .init({
        onLoad: 'login-required',
        // onLoad: 'check-sso',
        // silentCheckSsoRedirectUri: window.location.origin + '/check-sso.html',
    })
    .then(function (auth) {
        if (!auth) {
            window.location.reload();
        } else {
            window.keycloak = keycloak;
            try {
                startVueApp(appContainer);
                tracker.trackAppStarted(keycloak.token);
            }
            catch (e) {
                console.error(e);
            }
        }

        //Token Refresh
        setInterval(function () {
            keycloak
                .updateToken(180)
                .then(function (refreshed) {
                    if (refreshed) {
                        console.info('Authentication token refreshed');
                    }
                })
                .catch(function () {
                    console.error('Failed to refresh authentication token');
                });
        }, 60000);

    })
    .catch(() => {
        showAuthenticationFailedMessage(appContainer);
    });