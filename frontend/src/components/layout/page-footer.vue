<template>
    <footer class="pt-4 pb-4 text-center">
        <p>По вопросам организации проектного обучения и его сопровождения в сервисе TeamProject можно обратиться в Отдел организации проектного обучения по электронной почте <a href="mailto:project@urfu.ru">project@urfu.ru</a></p>
        <p>© ФГАОУ ВО «УрФУ имени первого Президента России Б.Н. Ельцина» 2020-{{ currentYear }}</p>
    </footer>
</template>

<script>
const today = new Date();
const currentYear = today.getFullYear();

export default {
    data: function () {
        return {
            currentYear: currentYear,
        };
    },
}
</script>