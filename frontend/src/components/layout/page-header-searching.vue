<template>
    <input type="text" class="search-input" placeholder="Поиск" v-model="textFilter" />
</template>

<script>
import { URL_PARAM_SEARCH } from '../../services/project_filter';
import { ROUTE_NAME_PROJECTS } from '../../routing/route_name';

export default {
    data: function () {
        return {
            timeout: null,
        };
    },
    computed: {
        textFilter: {
            get: vm => vm.$route.query.text || null,
            set: function (value) {
                const vm = this;
                if (vm.timeout) {
                    clearTimeout(vm.timeout);
                }
                vm.timeout = setTimeout(function () {
                    const query = {...vm.$route.query};
                    if (value) {
                        query[URL_PARAM_SEARCH] = value;
                    } else {
                        delete query[URL_PARAM_SEARCH];
                    }
                    vm.$router.push({
                        name: ROUTE_NAME_PROJECTS,
                        query: query,
                    });
                }, 500);
            },
        },
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .search-input {
        flex-grow: 2;
        max-width: 793px;

        @media @mobile-version {
            margin-right: 10px;
        }
    }
</style>