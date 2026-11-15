<template>
    <div class="tp-app">
        <div class="tp-app-left" :class="{ 'mobile-menu-opened': isMobileMenuOpened }">
            <div class="tp-app-left-top d-flex flex-row justify-content-between align-items-center">
                <a class="d-flex justify-content-center align-items-center" href="https://urfu.ru/ru/" target="_blank">
                    <img src="../../assets/img/urfu_logo_white_no_eltsyn.svg" alt="УрФУ" />
                </a>
                <button class="close-mobile-menu" @click="closeMobileMenu()" v-if="isMobileMenuOpened"><font-awesome-icon icon="times" /></button>
            </div>
            <div class="tp-app-left-bottom">
                <slot name="menu"></slot>
            </div>
        </div>
        <div class="tp-app-right">
            <div class="tp-app-right-top d-flex flex-row justify-content-start align-items-center">
                <button class="open-mobile-menu" @click="openMobileMenu()"><font-awesome-icon icon="bars" /></button>

                <div class="flex-grow-1">
                    <slot name="head"></slot>
                </div>
            </div>
            <div class="tp-app-right-bottom">
                <slot name="main"></slot>
            </div>
        </div>
    </div>
</template>

<script>
export default {
    data: function () {
        return {
            isMobileMenuOpened: false,
        };
    },
    methods: {
        openMobileMenu: function () {
            document.body.classList.add('stop-scroll');
            this.isMobileMenuOpened = true;
        },
        closeMobileMenu: function () {
            document.body.classList.remove('stop-scroll');
            this.isMobileMenuOpened = false;
        },
    },
    created: function () {
        const vm = this;
        vm.$router.beforeEach(() => {
            vm.closeMobileMenu();
            return true;
        });
    },
}
</script>

<style lang="less" scoped>
    @import url("@/styles/rules.less");

    @left-col-width: 250px;
    @top-row-height: 66px;
    @menu-text-color: #838790;
    @menu-background-color: #2e323a;

    .tp-app {
        position: relative;
        height: 100%;

        .tp-app-left {
            background-color: @menu-background-color;
            width: @left-col-width;
            height: 100vh;
            min-height: 100vh;
            max-height: 100vh;
            position: fixed;

            @media @mobile-version {
                right: 100%;
                transition: right 200ms ease-in-out;
                width: 100% !important;
                z-index: 1000;

                &.mobile-menu-opened {
                    right: 0;
                    overflow-y: auto;
                }
            }

            .tp-app-left-top {
                height: @top-row-height;
                margin: 0;
                // padding: 18px 32px;
                padding-left: 32px;
                border-bottom: 1px solid rgb(255 255 255 / 6%);

                @media @mobile-version {
                    // padding: 18px;
                    padding-left: 14px;
                    padding-right: 14px;
                }

                .close-mobile-menu {
                    height: 40px;
                    width: 40px;
                    border: none;
                    background: transparent;
                    margin-top: -5px;
                    color: @menu-text-color;
                    font-size: 20px;
                    line-height: 36px;
                    padding: 0;
                }
            }

            .tp-app-left-bottom {
                margin: 0;
                padding: 0;
                border: 0 none;
                height: calc(100vh - @top-row-height);
                overflow-y: auto;
                scrollbar-width: thin;
                scrollbar-color: #c4c4c4 @menu-background-color;

                @supports selector(::-webkit-scrollbar) {
                    &::-webkit-scrollbar {
                        width: 6px;
                        color: red;
                    }

                    &::-webkit-scrollbar-track {
                        background-color: @menu-background-color;
                    }

                    &::-webkit-scrollbar-button {
                        display: none;
                    }

                    &::-webkit-scrollbar-thumb {
                        background-color: #c4c4c4;
                    }
                }
            }
        }

        .tp-app-right {
            margin-left: @left-col-width;
            width: calc(100% - @left-col-width);

            @media @mobile-version {
                // в мобильной версии меню раскрывается во весь экран
                margin-left: 0 !important;
                width: 100% !important;
            }

            .tp-app-right-top {
                background-color: #fff;
                box-shadow: 0 1px 0 rgb(24 28 33 / 4%);
                height: @top-row-height;
                width: 100%;
                padding: 0 32px;

                @media @mobile-version {
                    background-color: @menu-background-color;
                    padding: 0 15px 0 0; // слева нет отступа, так как там кнопка "меню"
                }

                .open-mobile-menu {
                    display: none;
                    height: 40px;
                    width: 40px;
                    border: none;
                    background: transparent;
                    color: @menu-text-color;
                    font-size: 20px;
                    line-height: 27px;
                    padding: 0;
                    margin: 12px;

                    @media @mobile-version {
                        display: unset !important;
                    }
                }
            }

            .tp-app-right-bottom {
                padding: 32px;

                @media @mobile-version {
                    padding: 10px;
                }
            }
        }
    }
</style>