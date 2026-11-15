<template>
    <Card class="mb-2">
        <template #header>
            <EventHeader :person="event.person" :time="event.time">
                <template v-if="moreThanOne">разместил(а) документы</template>
                <template v-else>разместил(а) документ</template>
            </EventHeader>
        </template>

        <font-awesome-icon icon="file-alt" class="doc-img" />
        <ul class="list-unstyled m-0">
            <li v-for="(document, i) in event.entities" :key="i">
                <a class="file-link" :href="document.url" target="_blank" v-if="document.url">
                    <font-awesome-icon class="file-icon" :icon="getIconName(document.fileExtension)" />
                    <span>{{ document.title }}</span>
                </a>
                <span class="file-link" v-else>
                    <font-awesome-icon class="file-icon me-2" :icon="getIconName(document.fileExtension)" />
                    <span>{{ document.title }}</span>
                </span>
            </li>
        </ul>
    </Card>
</template>

<script>
import Card from '../../shared/card.vue';
import EventHeader from './project-timeline-event-header.vue';

export default {
    props: {
        event: Object,
    },
    computed: {
        moreThanOne: vm => 1 < vm.event.entities.length,
    },
    methods: {
        getIconName: function (fileExt) {
            if (['.doc', '.docx'].indexOf(fileExt) !== -1) {
                return 'file-word';
            } else if (['.xls', '.xlsx'].indexOf(fileExt) !== -1) {
                return 'file-excel';
            } else if (fileExt === '.pdf') {
                return 'file-pdf';
            } else if (['.jpg', '.jpeg', '.png', '.gif', '.bmp', '.svg'].indexOf(fileExt) !== -1) {
                return 'file-image';
            } else {
                return 'file'
            }
        },
    },
    components: {
        Card,
        EventHeader,
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules");

    .doc-img {
        position: absolute;
        width: 30px;
        height: 30px;
        border-radius: 50%;
        padding: 8px;
        left: -48px;
        top: 14px;
        color: #fff;
        background-color: #26b4ff;

        @media @mobile-version {
            left: -38px !important;
        }
    }

    li {
        margin-bottom: 6px;

        &:last-child {
            margin-bottom: 0;
        }
    }
</style>