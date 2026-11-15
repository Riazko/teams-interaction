export const customParamsSerializer = (params) => {
    const parts = [];
    
    Object.keys(params).forEach(key => {
        const value = params[key];
        
        if (value === null || value === undefined || value === '') {
            return;
        }
        
        if (Array.isArray(value)) {
            value.forEach(item => {
                if (item !== null && item !== undefined && item !== '') {
                    parts.push(`${encodeURIComponent(key)}=${encodeURIComponent(item)}`);
                }
            });
        } else {
            parts.push(`${key}=${value}`);
        }
    });
    
    return parts.join('&');
};