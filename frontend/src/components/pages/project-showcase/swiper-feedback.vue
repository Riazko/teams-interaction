<template>
    <h2 class="showcase-card__feedback-title">Отзывы</h2>
    <div v-if="Array.isArray(feedbacks) && feedbacks" class="showcase-card__carousel-feedback">
        <swiper :loop="true" :slides-per-view="3" :space-between="22" @swiper="onSwiper" @slideChange="onSlideChange">
            <swiper-slide v-for="(feedback, i) in feedbacks" :key="i" class="showcase-card__carousel-feedback-slide">
                <h2>{{ feedback?.who }}</h2>
                <h3 v-tooltip:top-start="getTitle(feedback)">{{ getTitle(feedback) }}</h3>
                <div class="showcase-card__carousel-feedback-slide-line"></div>
                <p>{{ truncateString(feedback?.feedback, 300) }}</p>
                <div class="showcase-card__carousel-feedback-slide-fillout"></div>
                <div>
                    <button v-if="feedback?.feedback.length > 300" class="showcase-card__carousel-feedback-slide-readmore" @click="readMore(feedback)">
                        Читать дальше
                    </button>
                </div>
            </swiper-slide>
        </swiper>
        <div v-if="Array.isArray(feedbacks) && feedbacks && feedbacks?.length > 3" class="showcase-card__carousel-feedback-nav">
            <button @click="goToPrev">
                <img src="@/assets/img/arrow-left.svg" alt="" />
            </button>
            <button @click="goToNext">
                <img src="@/assets/img/arrow-right.svg" alt="" />
            </button>
        </div>
    </div>
</template>

<script>
import { Swiper, SwiperSlide } from 'swiper/vue';

import 'swiper/css';

export default {
    props: {
        feedbacks: Array,
        openModalFeedback: Function,
    },
    data() {
        return {
            innerStyles: {},
            swiperInstance: null,
        }
    },

    methods: {
        onSwiper(swiper) {
            console.log(swiper);
            this.swiperInstance = swiper;
        },
        onSlideChange() { },
        getTitle(feedback) {
            if (feedback.who !== 'Студенты' && feedback.who !== 'Заведующий проектным обучением') {
                const obj = {presonName: feedback?.personName, orgName: feedback?.orgName, who: feedback?.jobPosition }
                const nonNullValues = Object.values(obj).filter(value => (value !== null && value !== undefined) && value !== '');
                
                return nonNullValues.join(', ');
            }
            return ' '
        },
        goToPrev() {
            if (this.swiperInstance) {
                this.swiperInstance.slidePrev();
            }
        },
        goToNext() {
            if (this.swiperInstance) {
                this.swiperInstance.slideNext();
            }
        },
        truncateString(str, maxLength) {
            if (str?.length <= maxLength) return str;
            return str?.slice(0, maxLength - 3) + '...';
        },
        readMore(feedback) {
            const info = `${feedback?.personName || ''}${feedback?.orgName || '' ? `, ${feedback?.orgName || ''}` : ''} ${feedback?.jobPosition || '' ? `, ${feedback?.jobPosition || ''}` : ''}`
            this.openModalFeedback(feedback?.who, info, feedback?.feedback)
        },
    },
    components: {
        Swiper,
        SwiperSlide,
    },
}
</script>

<style>
.showcase-card__feedback-title {
    color: #1e70cd;
    font-weight: 500;
    font-size: 20px;
    padding: 0 0 0 24px;
}

.showcase-card__carousel-feedback {
    margin-top: 24px;
}

.showcase-card__carousel-feedback-slide {
    border: 1px solid rgb(216 216 216);
    padding: 24px;
    height: 267px;
}

.showcase-card__carousel-feedback-slide h2 {
    color: #a9aaac;
    font-weight: 400;
    font-size: 14px;
}

.showcase-card__carousel-feedback-slide h3 {
    font-weight: 600;
    font-size: 14px;
    margin-top: 2px;
    overflow: hidden;
    display: -webkit-box;
    -webkit-line-clamp: 2;
    -webkit-box-orient: vertical;
}

.showcase-card__carousel-feedback-slide p {
    margin-top: 16px;
    font-size: 14px;
    font-weight: 400;
    white-space: normal;
}

.showcase-card__carousel-feedback-slide-line {
    height: 1px;
    width: 100%;
    background-color: #e7e8e8;
    margin-top: 13px;
}

.showcase-card__carousel-feedback-slide-fillout {
    flex: 1;
}

.showcase-card__carousel-feedback-nav {
    margin-left: calc(100% - 108px);
    margin-top: 14px;
    display: flex;
    gap: 20px;
}

.showcase-card__carousel-feedback-slide-readmore {
    margin-top: 8px;
    color: #305ffd;
    font-size: 14px;
}

.showcase-card__carousel-feedback-nav button {
    width: 44px;
    height: 44px;
    display: flex;
    align-items: center;
    justify-content: center;
    background-color: #f1f2f2;
    border-radius: 4px;
}
</style>