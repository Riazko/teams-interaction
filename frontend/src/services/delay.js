const delay_ms = async function (ms) {
    return new Promise(r => setTimeout(r, ms))
};

export default {
    delay_ms,
};