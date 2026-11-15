<template>
    <Loader :isLoading="loading" :hasFailed="loadingFailed">
        <div class="comments" v-if="comments && comments.length">
            <h4 class="comments-header">Комментарии от партнера</h4>
            <div v-for="comment in comments" :key="comment.id">
                <div class="comment">
                    <div class="comment-date">
                        {{ formatDateTime(comment.createdAt) }}
                        <span class="comment-author" v-if="comment.authorName">{{ comment.authorName }}</span>
                        <span class="comment-author" v-if="comment.authorRole"> ({{ comment.authorRole }})</span>
                    </div>
                    <div class="comment-text">{{ comment.comment }}</div>
                </div>
            </div>
        </div>
    </Loader>
</template>

<script>
import datasource from '../../../services/datasource';
import dateutils, { DATE_TIME_FORMAT_SHORT } from '../../../services/dateutils';

import Loader from '../../shared/loader.vue';

export default {
    props: {
        iterationId: [Number, String],
    },
    data: function () {
        return {
            loading: true,
            loadingFailed: false,
            comments: [],
        };
    },
    methods: {
        formatDateTime: function (value) {
            return dateutils.formatIsoDateTime(value, DATE_TIME_FORMAT_SHORT);
        },
        load: async function() {
            const vm = this;
            vm.loading = true;
            try {
                vm.comments = await datasource.getIterationCustomerComments(vm.iterationId);
                vm.loadingFailed = false;
            }
            catch {
                vm.loadingFailed = true;
            }
            finally {
                vm.loading = false;
            }
        },
    },
    created: function () {
        this.load();
    },
    watch: {
        iterationId: function () {
            this.load();
        },
    },
    components: {
        Loader,
    },
}
</script>

<style lang="less" scoped>
    .comments {
        margin-bottom: 28px;

        &-header {
            margin: 12px 0 16px;
        }
    }

    .comment {
        display: block;
        padding: 8px 12px;
        background: #f0f0f0;
        border-radius: 4px;
        margin-bottom: 12px;

        &-date {
            font-size: 11px;
        }

        &-author {
            font-size: 11px;
            font-weight: bold;
        }
    }
</style>