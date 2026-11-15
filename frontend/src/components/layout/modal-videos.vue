<template>
    <Modal size="lg" :closeable="false">
        <div class="d-flex justify-content-between align-items-center">
            <div class="flex-grow-0 flex-shrink-1">
                <button class="movie-nav-button" @click="prev()"><span class="movie-nav movie-nav-prev"></span></button>
            </div>
            <div class="flex-grow-1">
                <VideoPlayer
                    class="vjs-big-play-centered"
                    :src="`/media/video/${selectedMovie.id}.mp4`"
                    :poster="`/media/video/${selectedMovie.id}.jpg`"
                    :responsive="true"
                    :width="598"
                    :controls="true"
                    :fluid="true"
                    :disablePictureInPicture="true"
                    :enableDocumentPictureInPicture="false"
                    @play="trackPlaying"
                />
            </div>
            <div class="flex-grow-0 flex-shrink-1">
                <button class="movie-nav-button" @click="next()"><span class="movie-nav movie-nav-next"></span></button>
            </div>
        </div>
        <p class="movie-title fw-bold">{{ selectedMovie.title }}</p>
        <p class="movie-description">{{ selectedMovie.description }}</p>

        <template #footer="{ close }">
            <button class="btn btn-secondary" @click="close">Закрыть</button>
        </template>
    </Modal>
</template>

<script>
import tracker from '../../services/tracker';

import { VideoPlayer } from '@videojs-player/vue';

// import 'video.js/dist/lang/ru.js';
import 'video.js/dist/video-js.css';

import Modal from '../shared/modal.vue';

export default {
    data: function () {
        return {
            movies: [
                {
                    id: '74563a0b-e0f0-4e50-8f0a-1189fe2f9c30',
                    title: 'Цифровая трансформация сотрудничества вуза с партнерами',
                    description: 'В этом видео вы узнаете о вызовах, повлиявших на изменение отношений университета с партнерами, и о возможностях, возникающих в процессе взаимодействия. ' +
                        'Мы обсудим основные предпосылки создания информационной системы Личного кабинета партнера в УрФУ, её характеристики и преимущества.',
                    trackerAction: 'Видео, вызовы и возможности',
                },
                {
                    id: '1b951e08-d226-4f25-a2cc-a1b730bc06fd',
                    title: 'Концепция информационной системы "Личного кабинета партнера"',
                    description: 'В этом видео мы расскажем про взаимодействие вузов и партнеров, учитывая, как мировую практику, так и опыт УрФУ в этой сфере. ' +
                        'Рассмотрим причины создания информационной системы Личный кабинет партнера, основные подходы к её созданию и ключевые характеристики.',
                    trackerAction: 'Видео, концепция ЛКП',
                },
                {
                    id: '45d16e0c-4447-4658-95e8-5ee4f053ebba',
                    title: 'Преимущества информационной системы',
                    description: 'В этом видео рассмотрим преимущества, которые дает информационная система Личный кабинет партнера для всех участников процесса: ' +
                        'студентов, сотрудников вуза, взаимодействующих с партнерами и самих партнеров.',
                    trackerAction: 'Видео, преимущества ЛКП',
                },
            ],
            selectedMovieIndex: 0,
        };
    },
    computed: {
        selectedMovie: vm => vm.movies[vm.selectedMovieIndex],
    },
    methods: {
        trackPlaying: function () {
            const vm = this;

            // console.log(`Movie "${vm.selectedMovie.trackerAction}" started`);

            tracker.trackUserActivity(vm.$keycloak.token, 'main', vm.selectedMovie.trackerAction);
        },
        prev: function () {
            if (this.selectedMovieIndex === 0) {
                this.selectedMovieIndex = this.movies.length - 1;
            } else {
                this.selectedMovieIndex--;
            }
        },
        next: function () {
            if (this.selectedMovieIndex === this.movies.length - 1) {
                this.selectedMovieIndex = 0;
            } else {
                this.selectedMovieIndex++;
            }
        },
    },
    components: {
        Modal,
        VideoPlayer,
    },
}
</script>

<style lang="less" scoped>
    .movie-nav {
        border: solid #4ca7ff;
        border-width: 0 3px 3px 0;
        display: inline-block;
        padding: 3px;
        width: 24px;
        height: 24px;

        &-prev {
            transform: rotate(135deg);
            transform: rotate(135deg);
        }

        &-next {
            transform: rotate(-45deg);
            transform: rotate(-45deg);
        }

        &-button {
            border: none;
            background-color: inherit;
            padding: 14px 28px;
            font-size: 16px;
            cursor: pointer;
            display: inline-block;
        }
    }

    .movie-title {
        color: #45474b;
        margin: 24px 10px 0;
    }

    .movie-description {
        color: #45474b;
        margin: 20px 10px 0;
    }
</style>