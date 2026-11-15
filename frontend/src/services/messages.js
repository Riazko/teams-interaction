const getMessage = function (code) {
    switch (code) {
        case 'Beginning must be early than ending':
            return 'Дата окончания должна быть позже, чем дата начала';

        case 'The task deadline is earlier than the iteration begin date':
            return 'Срок выполнения не может быть ранее даты начала итерации';

        case 'The task deadline is later than the iteration end date':
            return 'Срок выполнения не может быть позднее даты завершения итерации';

        case 'The task deadline cannot be in the past':
            return 'Срок выполнения не может быть ранее текущей даты';

        case 'The period of new iteration can\'t be in the past':
            return 'Период выполнения создаваемой итерации должен быть не ранее текущей даты';

        case 'The beginning date of this iteration can\'t be changed':
            return 'Дата начала итерации не может быть изменена';

        case 'The ending date of this iteration can\'t be changed':
            return 'Дата окончания итерации не может быть изменена';

        case 'The period of this iteration intersects with the periods of other iterations':
            return 'Период выполнения этой итерации пересекается с периодом выполнения другой итерации';
    }
    return null;
};

export default {
    getMessage,
};