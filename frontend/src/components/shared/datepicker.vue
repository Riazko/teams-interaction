<template>
    <DatePicker
        v-model:value="internalValue"
        :editable="!disabled"
        lang="ru"
        type="date"
        format="DD.MM.YYYY"
        :input-class="{ 'has-error': hasError }"
        :disabled-date="disabledDates"
    />
</template>

<script>
import dateutils, { DATE_FORMAT_ISO } from '../../services/dateutils';

import DatePicker from 'vue-datepicker-next';

import 'vue-datepicker-next/index.css';
import 'vue-datepicker-next/locale/ru';

import { mapStores } from 'pinia';

import { useWorkspaceStore } from '../../stores/workspace-store';
import { useUserStore } from '../../stores/user-store';
import iteration from '@/services/datasource/iteration';

export default {
    props: {
        modelValue: [
            Object,
            String,
        ],
        disabled: {
            type: Boolean,
            required: false,
            default: false,
        },
        isDisable: {
            type: Boolean,
            default: false,
        },
        isDisableForMeeting: {
            type: Boolean,
            default: false
        },
        disablePastDates: {
            type: Boolean,
            default: false,
        },
        iterations: {
            default: [],
            type: Array
        },
        iteration: {
            default: {},
            type: Object
        },
        isBeginning: false,
        isEnding: false,
        hasError: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    emits: [
        'update:modelValue',
    ],
    methods: {
        disabledDates(date) {
            if (this.disablePastDates) {
                const today = new Date();
                today.setHours(0, 0, 0, 0);

                if (date < today) {
                    return true;
                }
            }

            if(this.isDisableForMeeting) {
                const today = new Date();
                today.setHours(0, 0, 0, 0);
                 if (date <= today) {
                    return true;
                }
            }
            if(!this.isDisable) return false
            if(this.isBeginning && this.iteration?.ending && new Date(this.iteration?.ending).setHours(0, 0, 0, 0) <= date) return true
            if(this.isEnding && this.iteration?.beginning && new Date(this.iteration?.beginning).setHours(0, 0, 0, 0) >= date) {return true}
            if(this.workspaceStore.roles.isCurator && !this.workspaceStore.roles.isProgramHead && !this.userStore.user.roles.isAdmin) {
                const today = new Date();
                today.setHours(0, 0, 0, 0);
                
                if (date < today) {
                    return true;
                }
            }

             for (const period of this.iterations) {
                const startDate = new Date(period.livePeriod.beginning).setHours(0, 0, 0, 0);;
                const endDate = new Date(period.livePeriod.ending).setHours(0, 0, 0, 0);;
                if (date >= startDate && date <= endDate) {
                    return true;
                }
            }
            
            return false;    
        },
    },
    computed: {
        ...mapStores(useWorkspaceStore, useUserStore),
        internalValue: {
            get: function () {
                return dateutils.parse(this.modelValue, DATE_FORMAT_ISO);
            },
            set: function (v) {
                if (v) {
                    this.$emit('update:modelValue', dateutils.format(v, DATE_FORMAT_ISO));
                } else {
                    this.$emit('update:modelValue', null);
                }
            },
        },
    },
    components: {
        DatePicker,
    },
};
</script>
