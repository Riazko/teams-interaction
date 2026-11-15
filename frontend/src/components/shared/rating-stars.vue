<template>
  <div class="rating-stars" :class="{ 'disabled': disabled }">
    <div 
      v-for="index in 5" 
      :key="index"
      class="star"
      :class="{ 
        'active': index <= currentRating,
        'hovered': !disabled && index <= hoverRating,
        disabled: disabled
      }"
      @click="!disabled && setRating(index)"
      @mouseover="!disabled && (hoverRating = index)"
      @mouseleave="!disabled && (hoverRating = 0)"
    >
      <img 
        v-if="(index <= currentRating) || (!disabled && index <= hoverRating)"
        :src="filledStar"
        alt="filled star"
        class="star-image"
        :class="{ 'hover-effect': !disabled && index <= hoverRating, [sizeClass]: true}"
      />
      <img 
        v-else
        :src="emptyStar"
        alt="empty star"
        class="star-image"
        :class="{ 'hover-effect': !disabled && index <= hoverRating, [sizeClass]: true}"
      />
    </div>
    
    <!-- Опционально: отображение числового значения -->
    <div v-if="showValue" class="rating-value">
      {{ currentRating }} {{ ratingText }}
    </div>
  </div>
</template>

<script>

export default {
  name: 'StarRating',
  
  props: {
    // Текущий рейтинг
    modelValue: {
      type: Number,
      default: 0,
      validator: (value) => {
        return value >= 0 && value <= 5;
      }
    },
    // Заблокировано ли изменение
    disabled: {
      type: Boolean,
      default: false
    },
    // Показывать ли числовое значение
    showValue: {
      type: Boolean,
      default: false
    },
    // Пути к изображениям звезд (можно передать извне или использовать по умолчанию)
    filledStarIcon: {
      type: String,
      default: require('@/assets/img/filledStar-icon.svg')
    },
    emptyStarIcon: {
      type: String,
      default: require('@/assets/img/star-icon.svg')
    },
    // Размер звезд
    size: {
      type: String,
      default: 'medium',
      validator: (value) => ['small', 'medium', 'large'].includes(value)
    }
  },
  
  emits: ['update:modelValue', 'change'],
  
  data() {
    return {
      currentRating: this.modelValue,
      hoverRating: 0
    };
  },
  
  computed: {
    // Полные пути к иконкам
    filledStar() {
      return this.filledStarIcon;
    },
    
    emptyStar() {
      return this.emptyStarIcon;
    },
    
    // Текст для отображения рейтинга (например: "5 звезд")
    ratingText() {
      return this.pluralize(this.currentRating, 'звезда', 'звезды', 'звёзд');
    },
    
    // CSS класс для размера
    sizeClass() {
      return `size-${this.size}`;
    }
  },
  
  watch: {
    modelValue(newVal) {
      this.currentRating = newVal;
    },
    
    currentRating(newVal, oldVal) {
      if (newVal !== oldVal) {
        this.$emit('update:modelValue', newVal);
        this.$emit('change', newVal);
      }
    }
  },
  
  methods: {
    // Установка рейтинга
    setRating(rating) {
      if (!this.disabled) {
        // Если кликнули на уже выбранную звезду - сбрасываем рейтинг
        this.currentRating = this.currentRating === rating ? 0 : rating;
      }
    },
    
    // Функция для множественного числа
    pluralize(number, form1, form2, form5) {
      const n = Math.abs(number);
      const lastTwo = n % 100;
      const lastOne = n % 10;
      
      if (lastTwo >= 11 && lastTwo <= 14) {
        return form5;
      }
      
      if (lastOne === 1) {
        return form1;
      } else if (lastOne >= 2 && lastOne <= 4) {
        return form2;
      } else {
        return form5;
      }
    },
    
    // Внешний метод для сброса рейтинга
    reset() {
      this.currentRating = 0;
      this.hoverRating = 0;
    },
    
    // Внешний метод для установки рейтинга
    setValue(value) {
      if (value >= 0 && value <= 5) {
        this.currentRating = value;
      }
    },
    
    // Внешний метод для получения текущего рейтинга
    getValue() {
      return this.currentRating;
    }
  },
  
  mounted() {
    // Проверяем наличие изображений
    if (!this.filledStar || !this.emptyStar) {
      console.warn('StarRating: Не указаны пути к изображениям звезд');
    }
  }
};
</script>

<style scoped>
        .rating-stars {
            display: flex;
            align-items: center;
            gap: 8px;
        }

        .star {
            cursor: pointer;
            transition: all 0.2s ease;
            position: relative;
        }

        .star:not(.disabled):hover {
            transform: scale(1.1);
        }

        .star-image {
            width: 39px;
        }

        .size-medium {
            width: 39px;
        }

        .size-small {
            width: 24px;
        }

        .size-large {
            width: 50px;
        }

        .disabled {
            cursor: default;
        }
</style>