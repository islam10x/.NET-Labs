namespace Library.Services;

// 409: breaks a business rule (book already on loan, member has 3 loans, ...)
public class LoanConflictException(string message) : Exception(message);

// 404: something the request points to does not exist
public class NotFoundException(string message) : Exception(message);
