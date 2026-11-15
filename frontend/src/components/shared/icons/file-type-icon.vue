<template>
    <img :src="imgSrc" alt="" />
</template>

<script>
const getIconFileName = (fileName) => {
    const extention = fileName && fileName.includes('.') ? fileName.slice(fileName.lastIndexOf('.') + 1) : '';

    if (extention === 'doc' || extention === 'docx' || extention === 'odt' || extention === 'rtf' || extention === 'tex') {
        return 'doc.svg'
    } else if (extention === 'png' || extention === 'jpg' || extention === 'jpeg' || extention === 'svg') {
        return 'file.svg'
    } else if (extention === 'pdf') {
        return 'pdf.svg'
    } else if (extention === 'xlsx' || extention === 'xls' || extention === 'xlsm' || extention === 'xlsb' || extention === 'xltx' || extention === 'xltm') {
        return 'xls.svg'
    } else {
        return 'any_file.svg'
    }
}

export default {
    props: {
        filetype: [String, null],
    },
    computed: {
        imgSrc: vm => require(`../../../assets/img/${getIconFileName(vm.filetype)}`),
    },
}
</script>