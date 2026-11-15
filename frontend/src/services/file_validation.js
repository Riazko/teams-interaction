const getIsAllowedFormatFile = (possibleFormats, fileName) => {
    const extention = fileName.includes('.') ? fileName.slice(fileName.lastIndexOf('.') + 1).toLowerCase() : '';
    return possibleFormats.some(exn => `${extention}` === exn.toLowerCase())
}

const getAnUnauthorizedFormatFile = (invalidFormats, fileName) => {
    const extention = fileName.includes('.') ? fileName.slice(fileName.lastIndexOf('.') + 1) : '';
    return invalidFormats.includes(extention.toLowerCase())
}

const validateFile = (file) => {
    const allowedFormats = ["pdf", "docx", "jpeg", "jpg", "png", "odt"];

    const fileExtension = file.name.split('.').pop().toLowerCase();
    const maxSize = 30

    if (!allowedFormats.includes(fileExtension)) {
        return false
    }

    if(!getIsAllowedSizeFile(file.base64, maxSize)) {
        return false
    }

    return true
}

const getIconNameExtention = (fileName) => {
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

const getIsAllowedSizeFile = (base64, maxSizeInBb) => {
    const cleanBase64String = base64.replace(/^data:.*?;base64,/, "");

    let sizeInBytes = (cleanBase64String.length * 3 / 4) -
                      ((cleanBase64String.endsWith('==') ? 2 :
                       cleanBase64String.endsWith('=') ? 1 : 0));

    const sizeInMb = Math.round((sizeInBytes / 1024 / 1024 + Number.EPSILON) * 100) / 100;
    
    if (sizeInMb > maxSizeInBb) return false

    return true

  }

  export const getIsUrl = (value) => {
    const urlRegex = /^(https?:\/\/)?([\da-z.-]+)\.([a-z.]{2,6})([/\w .-]*)*\/?$/;
    return urlRegex.test(value);
  }


export default { getIsAllowedFormatFile, getIconNameExtention, getIsAllowedSizeFile, getIsUrl, validateFile, getAnUnauthorizedFormatFile }
