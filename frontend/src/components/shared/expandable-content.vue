<template>
  <div class="card">
    <div 
      class="card-header d-flex justify-content-between align-items-center"
      :class="{ 'border-bottom-0 rounded-top': isExpanded }"
      @click="showArrow ? toggleExpand() : undefined"
      style="cursor: pointer;"
    >
        <!-- Заголовок и подзаголовок -->
        <div class="d-flex gap-2 align-center">
          <span v-html="title" style="font-size: 16px;" class="mb-0 fw-bold"></span>
          <span v-if="subtitle" style="font-size: 16px; color: #787c85;">{{ subtitle }}</span>
        </div>
      

        <div class="d-flex align-items-center gap-3">
            <!-- Бейдж и доп. информация -->
            <div class="d-flex align-items-center gap-2">
                <span class="badge" :class="badgeClass" v-if="badgeText">
                {{ badgeText }}
                </span>
            </div>

            <!-- Стрелочка -->
            <div v-if="showArrow" class="arrow-container">
                <img 
                    src='@/assets/img/arrow-down.svg' 
                    alt="arrow"
                    class="arrow-icon"
                    v-if="!isExpanded"
                />
                <img 
                    src='@/assets/img/arrow-up.svg' 
                    alt="arrow"
                    class="arrow-icon"
                    v-if="isExpanded"
                />
            </div>
        </div>
    </div>

    <!-- Раскрываемый контент (часть того же блока) -->
    <div v-if="isExpanded" class="card-body py-0 pb-2">
      <!-- Слот для контента -->
      <slot>
        <!-- Контент по умолчанию -->
        <div v-html="content" class="card-content"></div>
      </slot>
      
      <!-- Дополнительные действия -->
      <div class="mt-3" v-if="showActions">
        <div class="d-flex justify-content-end gap-2">
          <button 
            class="btn btn-outline-secondary btn-sm"
            @click.stop="handleCancel"
          >
            Отмена
          </button>
          <button 
            class="btn btn-primary btn-sm"
            @click.stop="handleConfirm"
          >
            Подтвердить
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
    
export default {
  name: 'ExpandableContent',
  
  props: {
    // Основные пропсы
    title: {
      type: String,
      required: true
    },
    subtitle: {
      type: String,
      default: ''
    },
    content: {
      type: String,
      default: ''
    },
    // Инициализация раскрытым
    initiallyExpanded: {
      type: Boolean,
      default: false
    },
    // Бейдж/метка
    badgeText: {
      type: String,
      default: ''
    },
    badgeType: {
      type: String,
      default: 'light',
      validator: (value) => {
        return ['primary', 'secondary', 'success', 'danger', 'warning', 'info', 'light', 'dark'].includes(value)
      }
    },
    showArrow: {
        type: Boolean,
        default: true
    },
    // Показывать кнопки действий
    showActions: {
      type: Boolean,
      default: false
    }
  },
  
  data() {
    return {
      isExpanded: this.initiallyExpanded
    }
  },
  
  computed: {
    badgeClass() {
      return `bg-${this.badgeType}`
    }
  },
  
  methods: {
    toggleExpand() {
      this.isExpanded = !this.isExpanded
      this.$emit('toggle', this.isExpanded)
    },
    
    handleConfirm() {
      this.$emit('confirm')
    },
    
    handleCancel() {
      this.$emit('cancel')
    }
  },
  
  // Следим за изменением пропса
  watch: {
    initiallyExpanded(newVal) {
      this.isExpanded = newVal
    }
  }
}
</script>

<style scoped>
.card {
    border: 1px solid #e9eaea;
    transition: all 0.2s ease;
    overflow: hidden;
}

.card-header {
    background-color: #fff;
    transition: background-color 0.2s ease;
    height: 54px;
}

.card-header:hover {
    cursor: pointer;
}

.arrow-container {
    width: 24px;
    height: 24px;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: transform 0.2s ease;
}

.card-content {
    line-height: 1.6;
    color: #495057;
}

.card-content ul,
.card-content ol {
    padding-left: 1.5rem;
    margin-bottom: 1rem;
}

.card-content li {
    margin-bottom: 0.25rem;
}

/* Плавная анимация раскрытия */
.card-body {
    animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
    from {
        opacity: 0;
        transform: translateY(-5px);
    }

    to {
        opacity: 1;
        transform: translateY(0);
    }
}

/* Для мобильных устройств */
@media (width <= 768px) {
    .card-header {
        padding: 0.75rem;
    }

    .card-body {
        padding: 0.75rem;
    }
}
</style>