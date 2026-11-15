<template>
    <DatePicker
        v-model:value="internalValue"
        :editable="!disabled"
        lang="ru"
        type="time"
        format="HH:mm"
        :minute-options="filteredMinutes"
        :hour-options="filteredHours"
        :show-second="false"
        :input-class="{ 'has-error': hasError }"
    />
</template>

<script>
import dateutils, { TIME_FORMAT_LONG } from '../../services/dateutils';

import DatePicker from 'vue-datepicker-next';
import 'vue-datepicker-next/index.css';
import 'vue-datepicker-next/locale/ru';

export default {
    props: {
        modelValue: String,
        disabled: {
            type: Boolean,
            required: false,
            default: false,
        },
        hasError: {
            type: Boolean,
            required: false,
            default: false,
        },
        beginningTime: {
            type: String,
            default: null
        },
        endingTime: {
            type: String,
            default: null
        },
        isBeginning: false,
        isEnding: false
    },
    emits: [
        'update:modelValue',
    ],
    data() {
        return {
            allMinutes: [0, 10, 20, 30, 40, 50],
            allHours: Array.from({ length: 24 }, (_, i) => i),
        };
    },
    computed: {
        internalValue: {
            get: function () {
                return dateutils.parse(this.modelValue, TIME_FORMAT_LONG);
            },
            set: function (v) {
                if (v) {
                    this.$emit('update:modelValue', dateutils.format(v, TIME_FORMAT_LONG));
                } else {
                    this.$emit('update:modelValue', null);
                }
            },
        },
        // Преобразование времени в минуты от начала дня
        beginningMinutes() {
            return this.timeToMinutes(this.beginningTime);
        },
        
        endingMinutes() {
            return this.timeToMinutes(this.endingTime);
        },
        
        currentMinutes() {
            return this.timeToMinutes(this.modelValue);
        },
        
        // Отфильтрованные часы
        filteredHours() {
            // Если нет ограничений, показываем все часы
            if (!this.isBeginning && !this.isEnding) {
                return this.allHours;
            }
            
            return this.allHours.filter(hour => {
                // Проверяем, доступен ли этот час
                return this.isHourAllowed(hour);
            });
        },
        
        // Отфильтрованные минуты
        filteredMinutes() {
            // Если нет ограничений, показываем все минуты
            if (!this.isBeginning && !this.isEnding) {
                return this.allMinutes;
            }
            
            // Если есть текущее значение, получаем выбранный час
            let selectedHour = null;
            if (this.currentMinutes !== null) {
                selectedHour = Math.floor(this.currentMinutes / 60);
            }
            
            return this.allMinutes.filter(minute => {
                // Проверяем, доступна ли эта минута
                return this.isMinuteAllowed(selectedHour, minute);
            });
        }
    },
    methods: {
        // Преобразование строки времени в минуты
        timeToMinutes(timeString) {
            if (!timeString) return null;
            
            try {
                const [hours, minutes] = timeString.split(':').map(Number);
                if (isNaN(hours) || isNaN(minutes)) return null;
                return hours * 60 + minutes;
            } catch (error) {
                console.error('Ошибка парсинга времени:', error);
                return null;
            }
        },
        
        // Преобразование минут в строку времени
        minutesToTime(minutes) {
            if (minutes === null || minutes === undefined) return '';
            const hours = Math.floor(minutes / 60);
            const mins = minutes % 60;
            return `${hours.toString().padStart(2, '0')}:${mins.toString().padStart(2, '0')}`;
        },
        
        // Проверка, доступен ли час
        isHourAllowed(hour) {
            const hourStartMinutes = hour * 60;
            const hourEndMinutes = hourStartMinutes + 59; // Конец часа (59 минут)
            
            // Для времени начала: час доступен, если его начало не позже endingTime
            if (this.isBeginning && this.endingMinutes !== null) {
                // Час доступен, если его начало (hour:00) <= endingTime
                return hourStartMinutes <= this.endingMinutes;
            }
            
            // Для времени окончания: час доступен, если его конец не раньше beginningTime
            if (this.isEnding && this.beginningMinutes !== null) {
                // Час доступен, если его конец (hour:59) >= beginningTime
                return hourEndMinutes >= this.beginningMinutes;
            }
            
            return true;
        },
        
        // Проверка, доступна ли минута
        isMinuteAllowed(hour, minute) {
            // Если час не указан, считаем минуту доступной
            if (hour === null) return true;
            
            const totalMinutes = hour * 60 + minute;
            
            // Для времени начала: минута доступна, если она <= endingTime
            if (this.isBeginning && this.endingMinutes !== null) {
                return totalMinutes <= this.endingMinutes;
            }
            
            // Для времени окончания: минута доступна, если она >= beginningTime
            if (this.isEnding && this.beginningMinutes !== null) {
                return totalMinutes >= this.beginningMinutes;
            }
            
            return true;
        },
    },
    components: {
        DatePicker,
    },
}
</script>