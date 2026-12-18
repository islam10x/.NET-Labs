namespace Library.Services;

public class LoanConflictException(string message) : Exception(message);

public class NotFoundException(string message) : Exception(message);
