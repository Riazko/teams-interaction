<template>
    <div class="carousel-custom">
        <div class="inner-custom" ref="innerCustom" :style="innerStyles">
            <div class="card-custom" v-for="card in cards" :key="card">
                {{ card }}
            </div>
        </div>
    </div>
    <button @click="prev">prev</button>
    <button @click="next">next</button>
</template>
  
<script>
export default {
    data () {
        return {
            cards: [1, 2, 3, 4, 5, 6, 7, 8],
            innerStyles: {},
            step: '',
            transitioning: false,
        };
    },
    methods: {
        setStep () {
            const innerWidth = this.$refs.innerCustom?.scrollWidth;
            const totalCards = this.cards.length;
            this.step = `${innerWidth / totalCards}px`;
        },
        next () {
            if (this.transitioning) return;

            this.transitioning = true;

            this.moveLeft();

            this.afterTransition(() => {
                const card = this.cards.shift();
                this.cards.push(card);
                this.resetTranslate();
                this.transitioning = false;
            })
        },
        prev () {
            if (this.transitioning) return;
    
            this.transitioning = true;
    
            this.moveRight();
    
            this.afterTransition(() => {
                const card = this.cards.pop();
                this.cards.unshift(card);
                this.resetTranslate();
                this.transitioning = false;
            })
        },
        moveLeft () {
            this.innerStyles = {
                transform: `translateX(-${this.step}) translateX(-${this.step})`,
            };
        },
        moveRight () {
            this.innerStyles = {
                transform: `translateX(${this.step}) translateX(-${this.step})`,
            };
        },
        afterTransition (callback) {
            const listener = () => {
                callback()
                this.$refs.innerCustom.removeEventListener('transitionend', listener)
            };
            this.$refs.innerCustom.addEventListener('transitionend', listener);
        },
        resetTranslate () {
            this.innerStyles = {
                transition: 'none',
                transform: `translateX(-${this.step})`,
            };
        },
    },
    mounted () {
        this.setStep();
        this.resetTranslate();
    },
}
</script>

<style>
.carousel-custom {
    width: 100%;
    overflow: hidden;
}

.inner-custom {
    transition: transform 0.2s;
    white-space: nowrap;
}

.card-custom {
    width: 33%;
    margin-right: 10px;
    display: inline-flex;

    /* optional */
    height: 40px;
    background-color: #39b1bd;
    color: white;
    border-radius: 4px;
    align-items: center;
    justify-content: center;
}

/* optional */
button {
    margin-right: 5px;
    margin-top: 10px;
}
</style>