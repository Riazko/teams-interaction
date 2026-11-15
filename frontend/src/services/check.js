function hasNonEmptyValue(obj) {
  for (let value of Object.values(obj)) {
    if (value !== undefined) {
      return true;
    }
  }
  return false;
}

function hasUndefinedOrEmpty(obj) {
  return Object.values(obj).some(value =>
    value === undefined || value === ''
  );
}

function checkArray(arr) {
  return arr.some(item =>
    typeof item === 'object' && hasUndefinedOrEmpty(item)
  );
}

function checkUndefinedForObject(obj) {
  return Object.entries(obj).every(([, value]) => 
    value === undefined || (typeof value === 'string' && value.trim() === '')
  );
}

function hasNonEmptyStringProperty(obj) {
  for (let key in obj) {
    if (typeof obj[key] !== 'undefined' && typeof obj[key] === 'string' && obj[key].trim() !== '') {
      return true;
    }
  }
  return false;
}

export { hasNonEmptyValue, checkArray, checkUndefinedForObject, hasNonEmptyStringProperty }