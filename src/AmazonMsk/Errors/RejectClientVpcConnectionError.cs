using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMsk.Core.ErrorResponse;
using AmazonMsk.Core.Models;
using AmazonMsk.Models;

namespace AmazonMsk.Errors;

public sealed class RejectClientVpcConnectionError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private RejectClientVpcConnectionError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
    }

    private static RejectClientVpcConnectionError AsBadRequestException(BadRequestException value) =>
        new(Optional<BadRequestException>.Some(value), default, default, default, default, default);

    private static RejectClientVpcConnectionError AsForbiddenException(ForbiddenException value) =>
        new(default, Optional<ForbiddenException>.Some(value), default, default, default, default);

    private static RejectClientVpcConnectionError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(default, default, Optional<InternalServerErrorException>.Some(value), default, default, default);

    private static RejectClientVpcConnectionError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(default, default, default, Optional<ServiceUnavailableException>.Some(value), default, default);

    private static RejectClientVpcConnectionError AsUnauthorizedException(UnauthorizedException value) =>
        new(default, default, default, default, Optional<UnauthorizedException>.Some(value), default);

    private static RejectClientVpcConnectionError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ForbiddenException, TResult> onForbiddenException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(RejectClientVpcConnectionError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ForbiddenException> onForbiddenException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(
            forbiddenExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(RejectClientVpcConnectionError)} holds no value.");
    }

    private static Task<RejectClientVpcConnectionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<RejectClientVpcConnectionError> Response { get; } = new(Create);
}
