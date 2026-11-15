<template>
  <div class="text-clamp-container" ref="container">
    <div 
      ref="textElement"
      :class="[
        'clamped-text',
        { 
          'clamped': !isExpanded, 
          'expanded': isExpanded
        }
      ]"
      :style="{ '--max-lines': maxLines }"
    >
      <slot>
        {{ text }}
      </slot>
    </div>
    
    <!-- Кнопка троеточия/развернуть -->
    <button 
      v-if="showButton && !isExpanded"
      class="ellipsis-button"
      @click="toggleExpand"
      aria-label="Развернуть текст"
    >
      ...
    </button>
    
    <!-- Кнопка "Скрыть" -->
    <button 
      v-if="showButton && isExpanded"
      class="toggle-button"
      @click="toggleExpand"
    >
      Скрыть
    </button>
  </div>
</template>

<script>
export default {
  name: 'TextClamp',
  
  props: {
    text: {
      type: String,
      default: ''
    },
    maxLines: {
      type: Number,
      default: 2
    },
    alwaysShowButton: {
      type: Boolean,
      default: false
    }
  },
  
  emits: ['toggle'],
  
  data() {
    return {
      isExpanded: false,
      showButton: false,
      observer: null,
      resizeObserver: null
    };
  },
  
  watch: {
    text() {
      this.$nextTick(() => {
        this.checkIfClampNeeded();
      });
    },
    
    isExpanded(newVal) {
      this.$emit('toggle', newVal);
    }
  },
  
  methods: {
    toggleExpand() {
      this.isExpanded = !this.isExpanded;
    },
    
    checkIfClampNeeded() {
      if (this.alwaysShowButton) {
        this.showButton = true;
        return;
      }
      
      if (!this.$refs.textElement) return;
      
      const element = this.$refs.textElement;
      
      // Сохраняем текущие классы
      const hadClampedClass = element.classList.contains('clamped');
      const hadExpandedClass = element.classList.contains('expanded');
      
      // Убираем все классы для чистого измерения
      element.classList.remove('clamped', 'expanded');
      
      // Ждем следующего тика для применения изменений
      this.$nextTick(() => {
        const fullHeight = element.scrollHeight;
        const clientHeight = element.clientHeight;
        
        // Вычисляем line-height
        const computedStyle = window.getComputedStyle(element);
        const lineHeight = parseFloat(computedStyle.lineHeight) || 20; // fallback
        const maxHeight = this.maxLines * lineHeight;
        
        // Восстанавливаем классы
        if (hadClampedClass) element.classList.add('clamped');
        if (hadExpandedClass) element.classList.add('expanded');
        
        // Проверяем, нужна ли обрезка
        this.showButton = fullHeight > maxHeight + 2; // небольшой запас
      });
    },
    
    expand() {
      this.isExpanded = true;
    },
    
    collapse() {
      this.isExpanded = false;
    },
    
    reset() {
      this.isExpanded = false;
      this.showButton = false;
      this.$nextTick(() => {
        this.checkIfClampNeeded();
      });
    },
    
    update() {
      this.checkIfClampNeeded();
    }
  },
  
  mounted() {
    // Даем время на рендеринг слота
    setTimeout(() => {
      this.checkIfClampNeeded();
    }, 100);
    
    // Наблюдаем за изменениями содержимого
    if (typeof MutationObserver !== 'undefined') {
      this.observer = new MutationObserver(() => {
        this.checkIfClampNeeded();
      });
      
      if (this.$refs.textElement) {
        this.observer.observe(this.$refs.textElement, {
          childList: true,
          subtree: true,
          characterData: true
        });
      }
    }
    
    // Наблюдаем за изменением размеров
    if (typeof ResizeObserver !== 'undefined') {
      this.resizeObserver = new ResizeObserver(() => {
        this.checkIfClampNeeded();
      });
      
      if (this.$refs.textElement) {
        this.resizeObserver.observe(this.$refs.textElement);
      }
    } else {
      window.addEventListener('resize', this.checkIfClampNeeded);
    }
  },
  
  beforeUnmount() {
    if (this.observer) {
      this.observer.disconnect();
    }
    if (this.resizeObserver) {
      this.resizeObserver.disconnect();
    }
    window.removeEventListener('resize', this.checkIfClampNeeded);
  }
};
</script>

<style scoped>
.text-clamp-container {
    position: relative;
    width: 100%;
    display: block;
}

.clamped-text {
    overflow: hidden;
    transition: all 0.3s ease;
    line-height: 1.5;
    overflow-wrap: break-word;
    overflow-wrap: break-word;
    position: relative;
    display: block;
}

/* Состояние с обрезкой */
.clamped-text.clamped {
    display: -webkit-box;
    -webkit-line-clamp: var(--max-lines, 2);
    -webkit-box-orient: vertical;
    text-overflow: ellipsis;
    overflow: hidden;

    /* Убираем стандартное троеточие */
    -webkit-box-pack: end;
}

/* Состояние без обрезки */
.clamped-text.expanded {
    display: block;
    -webkit-line-clamp: initial;
}

/* Кнопка троеточия (три точки) */
.ellipsis-button {
    position: absolute;
    right: 0;
    bottom: 0;
    background-color: white; /* Цвет должен совпадать с фоном */
    color: inherit;
    border: none;
    cursor: pointer;
    font-size: inherit;
    font-family: inherit;
    padding: 0 2px;
    height: 1.5em;
    line-height: 1.5;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    min-width: 24px;
    z-index: 2;

    /* Создаем небольшой градиент для плавного перехода */
    background: linear-gradient(90deg, transparent 0%, white 20%, white 100%);
}

/* При наведении на троеточие */
.ellipsis-button:hover {
    color: #4ca7ff;
}

/* Кнопка "Скрыть" */
.toggle-button {
    display: inline;
    width: 100%;
    background: none;
    border: none;
    color: #4ca7ff;
    cursor: pointer;
    font-size: 14px;
    padding: 0;
    font-weight: 500;
    text-align: left;
    transition: color 0.2s ease;
}

.toggle-button:hover {
    color: #0056b3;
    text-decoration: underline;
}

/* Убираем стандартное троеточие WebKit */
.clamped-text.clamped::after {
    display: none !important;
}

/* Адаптивность */
@media (width <= 768px) {
    .clamped-text {
        font-size: 14px;
        line-height: 1.4;
    }

    .toggle-button {
        font-size: 13px;
    }
}
</style>