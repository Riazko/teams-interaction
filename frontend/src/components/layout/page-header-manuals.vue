<template>
    <span class="help-block">
        <span class="help-title">Справка по сервису:</span>
        <span class="help-links">
            <a :href="urlManualCurator" target="_blank" class="help-link for-curator" v-tooltip:bottom="'Инструкция для кураторов'" v-if="showManualForCurators"></a>
            <a :href="urlManualStudent" target="_blank" class="help-link for-student" v-tooltip:bottom="'Инструкция для студентов'" v-if="showManualForStudents"></a>
            <a :href="urlManualEstRule" target="_blank" class="help-link rating" v-tooltip:bottom="'Правила оценки'"></a>
            <template v-if="isVideosEnabled">
                <span class="video-link-wrapper" ref="videos">
                    <img class="help-link video" :class="{ blink: isVideoInstructionsShown }" :src="urlVideoIcon" alt="" @click="openVideosModal()" v-tooltip:bottom="'Ознакомительные видео'" />
                </span>
                <template v-if="isOnboardingEnabled">
                    <VideosAnnounce ref="popper" v-show="isVideoInstructionsShown" @close="closeHelpModal()" />
                </template>
            </template>
        </span>
    </span>
</template>

<script>
const VIDEOS_ENABLED = false;
const ONBOARDING_ENABLED = false;

import { createPopper } from '@popperjs/core';
import { mapStores } from 'pinia';

import { useUserStore } from '../../stores/user-store';
import VideosModal from './modal-videos.vue';
import VideosAnnounce from './page-header-manuals-popup.vue';

export default {
    data: function () {
        return {
            isVideosEnabled: VIDEOS_ENABLED,
            isOnboardingEnabled: VIDEOS_ENABLED && ONBOARDING_ENABLED,
            urlManualCurator: require('@/assets/documents/manual_kurator_v1.7.pdf'),
            urlManualStudent: require('@/assets/documents/manual_student_v1.6.pdf'),
            urlManualEstRule: require('@/assets/documents/manual_estim_v1.6.pdf'),
            urlVideoIcon: require('@/assets/img/video.svg'),
        };
    },
    computed: {
        ...mapStores(useUserStore),
        user: vm => vm.userStore.user,
        showManualForCurators: function () {
            return !!(this.user && this.user.roles && (this.user.roles.isAdmin || this.user.roles.isCurator || this.user.roles.isExpert));
        },
        showManualForStudents: function () {
            return !!(this.user && this.user.roles && (this.user.roles.isAdmin || this.user.roles.isStudent));
        },
        isVideoInstructionsShown: vm => vm.user && vm.user.flags && vm.user.flags.isVideoInstructionsShown,
    },
    methods: {
        closeHelpModal: function () {
            this.userStore.closeAdvert();
        },
        openVideosModal: function () {
            const vm = this;

            vm.closeHelpModal();

            vm.$modals.open(VideosModal);
        },
        createPopupModal: function () {
            const button = this.$refs.videos;
            const popup = this.$refs.popper.$el;

            createPopper(button, popup, {
                placement: 'bottom',
                modifiers: [
                    {
                        name: 'offset',
                        options: {
                            offset: [-160, 16],
                        },
                    },
                ],
            });
        },
    },
    mounted: function () {
        if (this.isOnboardingEnabled) {
            this.createPopupModal();
            window.addEventListener('resize', this.createPopupModal);
            window.addEventListener('pageshow', this.createPopupModal);
        }
    },
    updated: function () {
        if (this.isOnboardingEnabled) {
            this.createPopupModal();
        }
    },
    unmounted: function () {
        if (this.isOnboardingEnabled) {
            window.removeEventListener('resize', this.createPopupModal);
            window.removeEventListener('pageshow', this.createPopupModal);
        }
    },
    components: {
        VideosAnnounce,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    .help-block {
        margin-left: 10px;
        margin-right: 55px;
        display: flex;
        justify-content: flex-start;
        align-items: center;

        .help-title {
            color: #adaeb0;
            font-size: 13px;
            line-height: 15px;
            margin-right: 16px;

            @media @mobile-version-phone {
                display: none;
            }
        }

        .help-links {
            display: flex;
            justify-content: flex-start;
            align-items: center;
            gap: 6px;

            .help-link {
                width: 20px;
                height: 20px;
                border-radius: 50%;
                display: flex;
                justify-content: center;
                align-items: center;
                color: #fff;
                font-size: 12px;
                font-weight: bold;
                line-height: 18px;
                text-decoration: none;
                cursor: pointer;

                &::after {
                    content: "?";
                }

                &:hover {
                    text-decoration: none;
                }

                &.for-curator {
                    background-color: #d9534f;
                }

                &.for-student {
                    background-color: #26b4ff;
                }

                &.rating {
                    background-color: #02bc77;
                }

                &.video {
                    background-color: #000;

                    &.blink {
                        animation: blink 1.5s infinite alternate;
                    }
                }
            }
        }
    }

    @keyframes blink {
        0% {
            opacity: 1;
        }

        50% {
            opacity: 0;
        }

        100% {
            opacity: 1;
        }
    }

    @media @mobile-version-phone {
        .video-link-wrapper {
            display: none;
        }
    }
</style>