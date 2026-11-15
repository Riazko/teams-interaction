<template>
    <div class="user-avatar" :class="{ 'highlight': highlight }">
        <div class="img-wrapper" ref="imgWrapper" v-if="userHasPhoto && !loadingFailed">
            <img :src="userPhotoUrl" :class="{ 'inactive': inactive }" @load="imgFit" @error="loadingFailed=true" alt="" ref="img" />
        </div>
        <UserAvatarLetters v-else :value="initials" :inactive="inactive" />
    </div>
</template>

<script>
import eventBus, { USER_PROFILE_CHANGED } from '../../services/event-bus';

import UserAvatarLetters from './user-avatar-letters.vue';

export default {
    props: {
        user: Object,
        noCacheArg: {
            type: [ String, Number, null ],
            required: false,
            default: null,
        },
        inactive: {
            type: Boolean,
            default: false,
            required: false,
        },
        highlight: {
            type: Boolean,
            default: false,
            required: false,
        },
    },
    data: function () {
        return {
            loadingFailed: false,
            updatedAvatarUrl: null,
        };
    },
    computed: {
        photoUrl: vm => vm.updatedAvatarUrl || vm.user.photo || vm.user.avatarUrl,
        userHasPhoto: vm => !!(vm.user && vm.photoUrl),
        userPhotoUrl: function () {
            if (this.userHasPhoto) {
                return this.noCacheArg ? `${this.photoUrl}?${this.noCacheArg}` : this.photoUrl;
            }
            return null;
        },
        initials: vm => vm.user && vm.user.fullname ? vm.user.fullname.split(' ', 2).map(x => x.substring(0, 1)).join('') : '?',
    },
    methods: {
        imgFit: function() {
            if (this.$refs.img.offsetHeight < this.$refs.imgWrapper.offsetHeight) {
                this.$refs.img.style.width = "auto";
                this.$refs.img.style.height = "100%";
            }
        },
        onUserProfileChanged: function (eventData) {
            const vm = this;
            
            if ((vm.user.hasOwnProperty('id') && (vm.user.id === eventData.id)) || (vm.user.hasOwnProperty('userId') && (vm.user.userId === eventData.id))) {
                vm.updatedAvatarUrl = eventData.avatarUrl;
            }
        },
    },
    created: function () {
        eventBus.on(USER_PROFILE_CHANGED, this.onUserProfileChanged);
    },
    unmounted: function () {
        eventBus.off(USER_PROFILE_CHANGED, this.onUserProfileChanged);
    },
    components: {
        UserAvatarLetters,
    },
}
</script>

<style lang="less" scoped>
    .user-avatar {
        border-radius: 50%;
        cursor: default;

        &.highlight {
            border: 2px solid #ff6442;
        }
    }

    .img-wrapper {
        position: relative;
        overflow: hidden;
        background-color: #fff;
        background-image: url("data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iMzAiIGhlaWdodD0iMzAiIHZpZXdCb3g9IjAgMCAzMCAzMCIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KPGNpcmNsZSBjeD0iMTUiIGN5PSIxNSIgcj0iMTUiIGZpbGw9IiNBREFFQjAiLz4KPHBhdGggZmlsbC1ydWxlPSJldmVub2RkIiBjbGlwLXJ1bGU9ImV2ZW5vZGQiIGQ9Ik0xMi40NDgzIDE0LjY5NDVDMTMuMjU5NyAxNC40MDA1IDE0LjEyNjUgMTQuMjUgMTUgMTQuMjVDMTUuODczNSAxNC4yNSAxNi43NDAzIDE0LjQwMDUgMTcuNTUxNyAxNC42OTQ1QzE4LjM2MyAxNC45ODg2IDE5LjEwNjIgMTUuNDIxNyAxOS43MzY1IDE1Ljk3MzNDMjAuMzY3MSAxNi41MjUgMjAuODczNCAxNy4xODU1IDIxLjIyMTIgMTcuOTJDMjEuMzQ0NiAxOC4xODA3IDIxLjQyMzggMTguNTQzMSAyMS40ODA4IDE4Ljg3MTlDMjEuNTQyMSAxOS4yMjUgMjEuNTkxOSAxOS42MzAyIDIxLjYzMTEgMjAuMDI3QzIxLjcwOTEgMjAuODE2NyAyMS43NSAyMS42MjMxIDIxLjc1IDIySDIwLjI1QzIwLjI1IDIxLjY4NzQgMjAuMjEzMyAyMC45MzI4IDIwLjEzODMgMjAuMTc0NUMyMC4xMDExIDE5Ljc5NzQgMjAuMDU1NSAxOS40MzE4IDIwLjAwMjkgMTkuMTI4MkMxOS45NDYgMTguODAwMiAxOS44OTI4IDE4LjYxOTYgMTkuODY1NCAxOC41NjE4QzE5LjYxMDEgMTguMDIyNSAxOS4yMzI1IDE3LjUyNTQgMTguNzQ4OCAxNy4xMDIxQzE4LjI2NDggMTYuNjc4NyAxNy42ODUxIDE2LjMzODQgMTcuMDQwNSAxNi4xMDQ3QzE2LjM5NiAxNS44NzExIDE1LjcwMjMgMTUuNzUgMTUgMTUuNzVDMTQuMjk3NyAxNS43NSAxMy42MDQgMTUuODcxMSAxMi45NTk1IDE2LjEwNDdDMTIuMzE0OSAxNi4zMzg0IDExLjczNTIgMTYuNjc4NyAxMS4yNTEyIDE3LjEwMjFDMTAuNzY3NSAxNy41MjU0IDEwLjM4OTkgMTguMDIyNSAxMC4xMzQ2IDE4LjU2MThDMTAuMTA3MiAxOC42MTk2IDEwLjA1NCAxOC44MDAyIDkuOTk3MTIgMTkuMTI4MkM5Ljk0NDQ2IDE5LjQzMTggOS44OTg5MiAxOS43OTc0IDkuODYxNjUgMjAuMTc0NUM5Ljc4NjcxIDIwLjkzMjggOS43NSAyMS42ODc0IDkuNzUgMjJIOC4yNUM4LjI1IDIxLjYyMzEgOC4yOTA4OCAyMC44MTY3IDguMzY4OTIgMjAuMDI3QzguNDA4MTQgMTkuNjMwMiA4LjQ1Nzk0IDE5LjIyNSA4LjUxOTE4IDE4Ljg3MTlDOC41NzYyMSAxOC41NDMxIDguNjU1NDQgMTguMTgwNyA4Ljc3ODg0IDE3LjkyQzkuMTI2NTcgMTcuMTg1NSA5LjYzMjkzIDE2LjUyNSAxMC4yNjM1IDE1Ljk3MzNDMTAuODkzOCAxNS40MjE3IDExLjYzNyAxNC45ODg2IDEyLjQ0ODMgMTQuNjk0NVoiIGZpbGw9IndoaXRlIi8+CjxwYXRoIGZpbGwtcnVsZT0iZXZlbm9kZCIgY2xpcC1ydWxlPSJldmVub2RkIiBkPSJNMTUgMTEuNUMxNi4zODA3IDExLjUgMTcuNSAxMC4zODA3IDE3LjUgOUMxNy41IDcuNjE5MjkgMTYuMzgwNyA2LjUgMTUgNi41QzEzLjYxOTMgNi41IDEyLjUgNy42MTkyOSAxMi41IDlDMTIuNSAxMC4zODA3IDEzLjYxOTMgMTEuNSAxNSAxMS41Wk0xNSAxM0MxNy4yMDkxIDEzIDE5IDExLjIwOTEgMTkgOUMxOSA2Ljc5MDg2IDE3LjIwOTEgNSAxNSA1QzEyLjc5MDkgNSAxMSA2Ljc5MDg2IDExIDlDMTEgMTEuMjA5MSAxMi43OTA5IDEzIDE1IDEzWiIgZmlsbD0id2hpdGUiLz4KPC9zdmc+");
        background-position: center;
        background-repeat: no-repeat;
        background-size: 30px;
        width: 30px;
        height: 30px;
        border-radius: 50%;

        img {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            width: 100%;
            height: auto;

            &.inactive {
                filter: grayscale(1);
            }
        }
    }
</style>