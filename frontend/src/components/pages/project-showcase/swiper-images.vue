<template>
    <div v-if="additionalImageUrls" class="showcase-card__carousel-images">
        <swiper :loop="true" :slides-per-view="1" :space-between="22" @swiper="onSwiper" @slideChange="onSlideChange">
            <swiper-slide v-for="(imgSrc, i) in additionalImageUrls" :key="i" class="showcase-card__carousel-images-slide">
                <img class="d-block w-100 swiper-image" @click="openImage(imgSrc)" :src="imgSrc.img" :alt="imgSrc.title" style="height: 335px; object-fit: cover;" />
            </swiper-slide>
        </swiper>
        <div v-if="additionalImageUrls?.length > 1" class="showcase-card__carousel-images-nav">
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
import 'swiper/css';
import { Swiper, SwiperSlide } from 'swiper/vue';

import ModalImage from './modal-image.vue';

export default {
    props: {
        additionalImageUrls: Array,
    },
    data() {
        return {
            innerStyles: {},
            swiperInstance: null,
        };
    },
    methods: {
        onSwiper(swiper) {
            this.swiperInstance = swiper;
        },
        onSlideChange() { },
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
        openImage(imgData) {
            this.$modals.open(ModalImage, {
                imgData: imgData,
            });
        },
    },
    components: {
        Swiper,
        SwiperSlide,
    },
}
</script>

<style>
.showcase-card__carousel-images {
    width: 100%;
}

.swiper-image:hover {
    cursor: pointer;
}

.showcase-card__carousel-images-nav {
    margin-left: calc(100% - 108px);
    margin-top: 14px;
    display: flex;
    gap: 20px;
}

.showcase-card__carousel-images-nav button {
    width: 44px;
    height: 44px;
    display: flex;
    align-items: center;
    justify-content: center;
    background-color: #f1f2f2;
    border-radius: 4px;
}
</style>