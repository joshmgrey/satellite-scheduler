namespace SatelliteScheduler.Api.Exceptions;

public class PassValidationException(string message) : Exception(message);

public class PassConflictException(string message) : Exception(message);