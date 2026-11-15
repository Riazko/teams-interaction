// import Vue from 'vue';
// import router from '../router';
// import projectStatus from '../constants/project-status';
// import routeName from '../constants/route-name';

const URL_PARAM_STATUS = 'status';
const URL_PARAM_EDU_YEAR = 'year';
const URL_PARAM_SEMESTER = 'semester';
const URL_PARAM_NUMBER_OF_ITERATIONS = 'noi';
const URL_PARAM_NUMBER_OF_STUDENTS = 'nos';
const URL_PARAM_WITHOUT_CURATOR = 'woc';
const URL_PARAM_EXTERNAL_CURATOR = 'ec';
const URL_PARAM_I_AM_A_CURATOR = 'iaac';
const URL_PARAM_PROGRAM = 'program';
const URL_PARAM_PROGRAM_ID = 'program_id';
const URL_PARAM_SEARCH = 'text';
const URL_PARAM_CATEGORY = 'category';
const URL_PARAM_EXPERT = 'has_experts';
const URL_PARAM_CURATOR = 'external_curator';
const URL_PARAM_EXPERTS_SCORE = 'experts_score';
const URL_PARAM_DIFFICULTY_LEVEL= "difficulty_level";
const URL_PARAM_CUSTOMER = 'customer_org';
const URL_PARAM_HAS_FEEDBACK= 'has_feedback';
const URL_PARAM_HAS_URFU_FEEDBACK = 'has_urfu_feedback';
const URL_PARAM_HAS_PROTECTION = 'has_protection';

// const filters = new Vue({
//     router,
//     methods: {
//         getStatus: function () {
//             return this.$route.query[URL_PARAM_STATUS] || projectStatus.any;
//         },
//         setStatus: function (value) {
//             this.setQueryParam(URL_PARAM_STATUS, value);
//             this.$emit('filtersChanged', {
//                 status: this.getStatus(),
//             });
//         },
//         setQueryParam: function (name, value) {
//             const queryParams = {...this.$route.query};

//             if (value) {
//                 queryParams[name] = value;
//             } else {
//                 delete queryParams[name];
//             }

//             this.$router.push({
//                 name: routeName.projects,
//                 query: queryParams,
//             });
//         },
//     },
// });

// export default filters;

export {
    URL_PARAM_STATUS,
    URL_PARAM_EDU_YEAR,
    URL_PARAM_SEMESTER,
    URL_PARAM_NUMBER_OF_ITERATIONS,
    URL_PARAM_NUMBER_OF_STUDENTS,
    URL_PARAM_WITHOUT_CURATOR,
    URL_PARAM_EXTERNAL_CURATOR,
    URL_PARAM_I_AM_A_CURATOR,
    URL_PARAM_PROGRAM,
    URL_PARAM_PROGRAM_ID,
    URL_PARAM_SEARCH,
    URL_PARAM_CATEGORY,
    URL_PARAM_CURATOR,
    URL_PARAM_EXPERT,
    URL_PARAM_EXPERTS_SCORE,
    URL_PARAM_DIFFICULTY_LEVEL,
    URL_PARAM_CUSTOMER,
    URL_PARAM_HAS_FEEDBACK,
    URL_PARAM_HAS_URFU_FEEDBACK,
    URL_PARAM_HAS_PROTECTION
};