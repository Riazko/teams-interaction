<template>
    <span>{{ eduTermTitle }} семестр {{ eduYears }} учебного года</span>
</template>

<script>
const getTermTitle = function (termNum) {
    if (termNum === 1) {
        return 'Осенний';
    } else if (termNum === 2) {
        return 'Весенний';
    } else {
        return 'Другой';
    }
};

export default {
    props: {
        eduYear: Number,
        eduTerm: Number,
    },
    computed: {
        eduYears: vm => `${vm.eduYear}/${vm.eduYear + 1}`,
        eduTermTitle: vm => getTermTitle(vm.eduTerm),
    },

}
</script>