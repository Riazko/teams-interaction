/**
 * This sends activity info to user profile.
 * @function
 * @param {string} token - users keycloak token
 * @param {object} info - description (serviceName required)
 * { 
 *  serviceName:'service',
 *  serviceSection:'section',
 *  actionMessage: 'user enters page',
 *  orgInn: 'organization inn',
 *  orgTitle: 'organization title',
 *  orgPost: 'organization post'
 * }
 */
function v(token, info) {
  var xhr = new XMLHttpRequest();
  xhr.open('POST', 'https://lk-activity-api.my1.urfu.ru/activity');
  xhr.setRequestHeader('Authorization', 'Bearer ' + token);
  xhr.setRequestHeader('Content-Type', 'application/json');
  xhr.send(JSON.stringify(info));
}

const SERVICE_NAME = 'teamproject';

/**
 * Сообщает в сервис сбора статистики посещений о входе пользователя в сервис TeamProject
 * @param {*} token 
 */
const trackAppStarted = function (token) {
    v(token, {
        serviceName: SERVICE_NAME,
    });
};

/**
 * Сообщает в сервис сбора статистики о совершенном пользователем действии
 * @param {*} token Токен аутентификации
 * @param {String} section Раздел сайта
 * @param {String} action Действие пользователя
 */
const trackUserActivity = function (token, section, action) {
    v(token, {
        serviceName: SERVICE_NAME,
        serviceSection: section,
        actionMessage: action,
    });
};

/**
 * Сообщает в сервис сбора статистики о посещении витрины проектов
 * @param {*} token Токен аутентификации
 */
const trackShowcaseVisited = function (token) {
    v(token, {
        serviceName: SERVICE_NAME,
        serviceSection: "showcase",
    });
};

const trackProtectionVisited = function (token) {
    v(token, {
        serviceName: SERVICE_NAME,
        serviceSection: "protections",
    });
};

export default {
    trackAppStarted,
    trackUserActivity,
    trackShowcaseVisited,
    trackProtectionVisited
};