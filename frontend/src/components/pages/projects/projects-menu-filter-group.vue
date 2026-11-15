<template>
    <section class="filter-group">
        <h2 class="filter-group-title" @click="toggle()" :class="{ 'collapsable': collapsable }">
            <span>{{ title }}</span>
            <span v-if="collapsable">
                <font-awesome-icon icon="angle-down" v-if="expanded" />
                <font-awesome-icon icon="angle-right" v-else />
            </span>
        </h2>
        <transition>
            <div class="filter-group-content" v-if="expanded || !collapsable">
                <slot></slot>
            </div>
        </transition>
    </section>
</template>

<script>
export default {
    props: {
        title: String,
        collapsable: {
            type: Boolean,
            required: false,
            default: true,
        },
        isExpanded: {
            type: Boolean,
            required: false,
            default: false,
        },
    },
    data: function () {
        return {
            expanded: this.isExpanded,
        };
    },
    methods: {
        expand: function () {
            this.expanded = true;
        },
        collapse: function () {
            this.expanded = false;
        },
        toggle: function () {
            this.expanded ? this.collapse() : this.expand();
        },
    },
    watch: {
        isExpanded: function (newValue) {
            if (newValue) {
                this.expanded = true;
            }
        },
    },
}
</script>

<style lang="less" scoped>
    .filter-group {
        margin-top: 20px;

        &:first-child {
            margin-top: 0;
        }

        .filter-group-title {
            font-size: 14px;
            line-height: 18px;
            color: #787c85;
            margin-bottom: 18px;
            display: flex;
            justify-content: space-between;

            &.collapsable {
                cursor: pointer;
            }
        }
        // .filter-group-content {}
    }
</style>