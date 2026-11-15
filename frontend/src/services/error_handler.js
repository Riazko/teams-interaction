import {moveToNewLine} from './format_text'

export const errorHandler = (error, customMessage) => {
    if (error.response?.data && error.response.data.message) {
        return error.response.data.message
    } else if (error.response?.data && error.response.data.errors) {
        const errorString = Object.entries(error.response.data.errors).reduce((acc, curr) => {
            acc += curr[1]
            return acc
        }, '')
        return moveToNewLine(errorString)
    }
    return customMessage || 'Ошибка, невозможно обработать запрос'
}