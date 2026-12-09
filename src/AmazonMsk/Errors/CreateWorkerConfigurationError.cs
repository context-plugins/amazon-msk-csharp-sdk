using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMsk.Core.ErrorResponse;
using AmazonMsk.Core.Models;
using AmazonMsk.Models;

namespace AmazonMsk.Errors;

public sealed class CreateWorkerConfigurationError : ApiError
{
    private readonly Optional<KafkaconnectBadRequestException> _kafkaconnectBadRequestExceptionValue;

    private readonly Optional<KafkaconnectConflictException> _kafkaconnectConflictExceptionValue;

    private readonly Optional<KafkaconnectForbiddenException> _kafkaconnectForbiddenExceptionValue;

    private readonly Optional<KafkaconnectInternalServerErrorException> _kafkaconnectInternalServerErrorExceptionValue;

    private readonly Optional<KafkaconnectNotFoundException> _kafkaconnectNotFoundExceptionValue;

    private readonly Optional<KafkaconnectServiceUnavailableException> _kafkaconnectServiceUnavailableExceptionValue;

    private readonly Optional<KafkaconnectTooManyRequestsException> _kafkaconnectTooManyRequestsExceptionValue;

    private readonly Optional<KafkaconnectUnauthorizedException> _kafkaconnectUnauthorizedExceptionValue;

    private CreateWorkerConfigurationError(Optional<KafkaconnectBadRequestException> kafkaconnectBadRequestExceptionValue,
        Optional<KafkaconnectConflictException> kafkaconnectConflictExceptionValue,
        Optional<KafkaconnectForbiddenException> kafkaconnectForbiddenExceptionValue,
        Optional<KafkaconnectInternalServerErrorException> kafkaconnectInternalServerErrorExceptionValue,
        Optional<KafkaconnectNotFoundException> kafkaconnectNotFoundExceptionValue,
        Optional<KafkaconnectServiceUnavailableException> kafkaconnectServiceUnavailableExceptionValue,
        Optional<KafkaconnectTooManyRequestsException> kafkaconnectTooManyRequestsExceptionValue,
        Optional<KafkaconnectUnauthorizedException> kafkaconnectUnauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _kafkaconnectBadRequestExceptionValue = kafkaconnectBadRequestExceptionValue;
        _kafkaconnectConflictExceptionValue = kafkaconnectConflictExceptionValue;
        _kafkaconnectForbiddenExceptionValue = kafkaconnectForbiddenExceptionValue;
        _kafkaconnectInternalServerErrorExceptionValue = kafkaconnectInternalServerErrorExceptionValue;
        _kafkaconnectNotFoundExceptionValue = kafkaconnectNotFoundExceptionValue;
        _kafkaconnectServiceUnavailableExceptionValue = kafkaconnectServiceUnavailableExceptionValue;
        _kafkaconnectTooManyRequestsExceptionValue = kafkaconnectTooManyRequestsExceptionValue;
        _kafkaconnectUnauthorizedExceptionValue = kafkaconnectUnauthorizedExceptionValue;
    }

    private static CreateWorkerConfigurationError AsKafkaconnectBadRequestException(KafkaconnectBadRequestException value) =>
        new(
            Optional<KafkaconnectBadRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectConflictException(KafkaconnectConflictException value) =>
        new(
            default,
            Optional<KafkaconnectConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectForbiddenException(KafkaconnectForbiddenException value) =>
        new(
            default,
            default,
            Optional<KafkaconnectForbiddenException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectInternalServerErrorException(KafkaconnectInternalServerErrorException value) =>
        new(
            default,
            default,
            default,
            Optional<KafkaconnectInternalServerErrorException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectNotFoundException(KafkaconnectNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<KafkaconnectNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectServiceUnavailableException(KafkaconnectServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<KafkaconnectServiceUnavailableException>.Some(value),
            default,
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectTooManyRequestsException(KafkaconnectTooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<KafkaconnectTooManyRequestsException>.Some(value),
            default,
            default);

    private static CreateWorkerConfigurationError AsKafkaconnectUnauthorizedException(KafkaconnectUnauthorizedException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<KafkaconnectUnauthorizedException>.Some(value),
            default);

    private static CreateWorkerConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetKafkaconnectBadRequestException([NotNullWhen(true)] out KafkaconnectBadRequestException? value) =>
        _kafkaconnectBadRequestExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectConflictException([NotNullWhen(true)] out KafkaconnectConflictException? value) =>
        _kafkaconnectConflictExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectForbiddenException([NotNullWhen(true)] out KafkaconnectForbiddenException? value) =>
        _kafkaconnectForbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectInternalServerErrorException([NotNullWhen(true)] out KafkaconnectInternalServerErrorException? value) =>
        _kafkaconnectInternalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectNotFoundException([NotNullWhen(true)] out KafkaconnectNotFoundException? value) =>
        _kafkaconnectNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectServiceUnavailableException([NotNullWhen(true)] out KafkaconnectServiceUnavailableException? value) =>
        _kafkaconnectServiceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectTooManyRequestsException([NotNullWhen(true)] out KafkaconnectTooManyRequestsException? value) =>
        _kafkaconnectTooManyRequestsExceptionValue.TryGetValue(out value);

    public bool TryGetKafkaconnectUnauthorizedException([NotNullWhen(true)] out KafkaconnectUnauthorizedException? value) =>
        _kafkaconnectUnauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<KafkaconnectBadRequestException, TResult> onKafkaconnectBadRequestException,
        Func<KafkaconnectConflictException, TResult> onKafkaconnectConflictException,
        Func<KafkaconnectForbiddenException, TResult> onKafkaconnectForbiddenException,
        Func<KafkaconnectInternalServerErrorException, TResult> onKafkaconnectInternalServerErrorException,
        Func<KafkaconnectNotFoundException, TResult> onKafkaconnectNotFoundException,
        Func<KafkaconnectServiceUnavailableException, TResult> onKafkaconnectServiceUnavailableException,
        Func<KafkaconnectTooManyRequestsException, TResult> onKafkaconnectTooManyRequestsException,
        Func<KafkaconnectUnauthorizedException, TResult> onKafkaconnectUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetKafkaconnectBadRequestException(
                out var kafkaconnectBadRequestExceptionValue) => onKafkaconnectBadRequestException(
                kafkaconnectBadRequestExceptionValue),
            _ when TryGetKafkaconnectConflictException(
                out var kafkaconnectConflictExceptionValue) => onKafkaconnectConflictException(
                kafkaconnectConflictExceptionValue),
            _ when TryGetKafkaconnectForbiddenException(
                out var kafkaconnectForbiddenExceptionValue) => onKafkaconnectForbiddenException(
                kafkaconnectForbiddenExceptionValue),
            _ when TryGetKafkaconnectInternalServerErrorException(
                out var kafkaconnectInternalServerErrorExceptionValue) => onKafkaconnectInternalServerErrorException(
                kafkaconnectInternalServerErrorExceptionValue),
            _ when TryGetKafkaconnectNotFoundException(
                out var kafkaconnectNotFoundExceptionValue) => onKafkaconnectNotFoundException(
                kafkaconnectNotFoundExceptionValue),
            _ when TryGetKafkaconnectServiceUnavailableException(
                out var kafkaconnectServiceUnavailableExceptionValue) => onKafkaconnectServiceUnavailableException(
                kafkaconnectServiceUnavailableExceptionValue),
            _ when TryGetKafkaconnectTooManyRequestsException(
                out var kafkaconnectTooManyRequestsExceptionValue) => onKafkaconnectTooManyRequestsException(
                kafkaconnectTooManyRequestsExceptionValue),
            _ when TryGetKafkaconnectUnauthorizedException(
                out var kafkaconnectUnauthorizedExceptionValue) => onKafkaconnectUnauthorizedException(
                kafkaconnectUnauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateWorkerConfigurationError)} holds no value.")
        };

    public void Match(Action<KafkaconnectBadRequestException> onKafkaconnectBadRequestException,
        Action<KafkaconnectConflictException> onKafkaconnectConflictException,
        Action<KafkaconnectForbiddenException> onKafkaconnectForbiddenException,
        Action<KafkaconnectInternalServerErrorException> onKafkaconnectInternalServerErrorException,
        Action<KafkaconnectNotFoundException> onKafkaconnectNotFoundException,
        Action<KafkaconnectServiceUnavailableException> onKafkaconnectServiceUnavailableException,
        Action<KafkaconnectTooManyRequestsException> onKafkaconnectTooManyRequestsException,
        Action<KafkaconnectUnauthorizedException> onKafkaconnectUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetKafkaconnectBadRequestException(
            out var kafkaconnectBadRequestExceptionValue)) onKafkaconnectBadRequestException(
            kafkaconnectBadRequestExceptionValue);
        else if (TryGetKafkaconnectConflictException(
            out var kafkaconnectConflictExceptionValue)) onKafkaconnectConflictException(
            kafkaconnectConflictExceptionValue);
        else if (TryGetKafkaconnectForbiddenException(
            out var kafkaconnectForbiddenExceptionValue)) onKafkaconnectForbiddenException(
            kafkaconnectForbiddenExceptionValue);
        else if (TryGetKafkaconnectInternalServerErrorException(
            out var kafkaconnectInternalServerErrorExceptionValue)) onKafkaconnectInternalServerErrorException(
            kafkaconnectInternalServerErrorExceptionValue);
        else if (TryGetKafkaconnectNotFoundException(
            out var kafkaconnectNotFoundExceptionValue)) onKafkaconnectNotFoundException(
            kafkaconnectNotFoundExceptionValue);
        else if (TryGetKafkaconnectServiceUnavailableException(
            out var kafkaconnectServiceUnavailableExceptionValue)) onKafkaconnectServiceUnavailableException(
            kafkaconnectServiceUnavailableExceptionValue);
        else if (TryGetKafkaconnectTooManyRequestsException(
            out var kafkaconnectTooManyRequestsExceptionValue)) onKafkaconnectTooManyRequestsException(
            kafkaconnectTooManyRequestsExceptionValue);
        else if (TryGetKafkaconnectUnauthorizedException(
            out var kafkaconnectUnauthorizedExceptionValue)) onKafkaconnectUnauthorizedException(
            kafkaconnectUnauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateWorkerConfigurationError)} holds no value.");
    }

    private static Task<CreateWorkerConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<KafkaconnectBadRequestException>().As(AsKafkaconnectBadRequestException),
            401 => response.Json<KafkaconnectUnauthorizedException>().As(AsKafkaconnectUnauthorizedException),
            403 => response.Json<KafkaconnectForbiddenException>().As(AsKafkaconnectForbiddenException),
            404 => response.Json<KafkaconnectNotFoundException>().As(AsKafkaconnectNotFoundException),
            409 => response.Json<KafkaconnectConflictException>().As(AsKafkaconnectConflictException),
            429 => response.Json<KafkaconnectTooManyRequestsException>().As(AsKafkaconnectTooManyRequestsException),
            500 => response.Json<KafkaconnectInternalServerErrorException>().As(
                AsKafkaconnectInternalServerErrorException),
            503 => response.Json<KafkaconnectServiceUnavailableException>().As(
                AsKafkaconnectServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateWorkerConfigurationError> Response { get; } = new(Create);
}
