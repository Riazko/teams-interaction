class ApiError extends Error {};

class ForbiddenError extends ApiError {};

class NotFoundError extends ApiError {};

class ValidationError extends ApiError {
    constructor (data) {
        super();
        this.fieldErrors = data.errors;
    }
};

export {
    ForbiddenError,
    NotFoundError,
    ValidationError,
}