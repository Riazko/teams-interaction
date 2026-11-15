function checkOneUppercase(str) {
    let uppercaseCount = 0;
    for (let char of str) {
        if (char.toUpperCase() === char) {
            uppercaseCount++;
        }
    }
    return uppercaseCount === 1;
}

function isUpperCase(char) {
    return char === char.toUpperCase();
}

const splitByUpperCase = (str) => {
    return  str.split('').map(symbol => {
      if(isUpperCase(symbol)) {
        return `.\n${symbol}`
      }
      return symbol
    }).join('')
    }

const moveToNewLine = (str) => {
    return str.split(' ').map((text, id) => {
        if (checkOneUppercase(text) && id !== 0) {
          return `${splitByUpperCase(str.split(' ')[id])}`;
        }
        return text;
      }).join(' ')
}

function pluralize(number, form1, form2, form5) {
    // Приводим к числу и берем абсолютное значение
    const n = Math.abs(parseInt(number, 10));
    
    // Исключения: 11, 12, 13, 14
    const lastTwoDigits = n % 100;
    if (lastTwoDigits >= 11 && lastTwoDigits <= 14) {
        return form5;
    }
    
    // Определяем по последней цифре
    const lastDigit = n % 10;
    
    if (lastDigit === 1) {
        return form1;
    } else if (lastDigit >= 2 && lastDigit <= 4) {
        return form2;
    } else {
        return form5;
    }
}

function getInitials(name) {
    const details = name.split(' ')
    if(details.length === 3) {
        const nameStudent = details[1][0]
        const patronymic = details[2][0]

        return details[0] + " " + nameStudent + '. ' + patronymic + '.'
    } else if (details.length === 2){
        const nameStudent = details[1][0]

        return details[0] + " " + nameStudent + '.'
    } else {
        return name
    }
}

export { moveToNewLine, checkOneUppercase, isUpperCase, splitByUpperCase, pluralize, getInitials }