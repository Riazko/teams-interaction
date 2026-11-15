<template>
    <Card class="comments">
        <h3 class="title">Комментарии для вас</h3>

        <div class="comment comment-from-curator" v-if="curator && comments.fromCurator">
            <div class="d-flex flex-row justify-content-start align-items-center">
                <UserAvatar :user="curator.person" v-tooltip:top="curator.person.fullname" />
                <p class="title">Куратор проекта</p>
            </div>
            <p class="message">{{ comments.fromCurator }}</p>
        </div>

        <div class="comment comment-from-student" v-for="(comment, index) in comments.fromStudents" :key="index">
            <div class="d-flex flex-row justify-content-start align-items-center">
                <div class="circle">УП</div>
                <p class="title">Участник проекта</p>
            </div>
            <p class="message">{{ comment }}</p>
        </div>
    </Card>
</template>

<script>
import Card from '../../shared/card.vue';
import UserAvatar from '../../shared/user-avatar.vue';

export default {
    props: {
        comments: Object,
        curator: Object,
    },
    components: {
        Card,
        UserAvatar,
    },
}
</script>

<style lang="less" scoped>
    .comments {
        .title {
            font-weight: bold;
            font-size: 16px;
            line-height: 24px;
            margin: 0;
        }

        .comment {
            border-bottom: 1px solid #f0f0f0;
            padding-top: 19px;
            padding-bottom: 21px;

            &:last-child {
                border-bottom: none;
                padding-bottom: 0;
            }

            .circle {
                width: 30px;
                height: 30px;
                border-radius: 50%;
                display: flex;
                justify-content: center;
                align-items: center;
                color: #fff;
                font-size: 13px;
                line-height: 22px;
                cursor: default;
            }

            .title {
                margin-left: 8px;
            }

            .message {
                border-radius: 0.25rem;
                box-shadow: none;
                // display: inline-block;
                padding: 6px 12px;
                margin-top: 6px;
                margin-left: 39px;
            }
        }

        .comment-from-curator {
            .circle {
                background: #ec4a78;
            }

            .title {
                font-weight: 500;
                font-size: 18px;
                line-height: 22px;
            }

            .message {
                background-color: #fef3cd;
                font-size: 16px;
                line-height: 24px;
            }
        }

        .comment-from-student {
            .circle {
                background: #4ca7ff;
            }

            .title {
                font-weight: 400;
                font-size: 14px;
                line-height: 22px;
            }

            .message {
                background-color: #f0f0f0;
                font-size: 14px;
                line-height: 24px;
            }
        }
    }
</style>