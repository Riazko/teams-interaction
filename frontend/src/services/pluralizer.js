export default {
    /**
     * @param {number} amount Количество
     * @param {string} variant1 Форма слова для количества 1, 21, 31 и т.д.
     * @param {string} variant2 Форма слова для количества 2-4, 22-24, 32-34 и т.д.
     * @param {string} variant3 Форма слова для количества 0, 5-20, 25-30, 35-40 и т.д.
     * @returns {string} Форма слова для заданного первым аргументом количества
     */
    pluralize: function (amount, variant1, variant2, variant3) {
        const intvalue = parseInt(amount, 10);

        if (Number.isNaN(intvalue)) {
            throw new Error('First argument must be a number')
        }

        if ((intvalue % 10 == 1) && (intvalue % 100 != 11)) {
            // 1, 21, 31, etc
            return variant1;
        } else if ((intvalue % 10 >= 2) && (intvalue % 10 <= 4) && ((intvalue % 100 < 10) || (intvalue % 100 >= 20))) {
            // 2-4, 22-24, 32-34, etc
            return variant2;
        } else {
            // 0, 5-20, 25-30, 35-40, etc
            return variant3;
        }
    },
}