using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonMsk.Core.ErrorResponse;
using AmazonMsk.Core.Models;
using AmazonMsk.Models;

namespace AmazonMsk.Errors;

public sealed class CreateTopicError : ApiError
{
    private readonly Optional<BadRequestException> _badRequestExceptionValue;

    private readonly Optional<ClusterConnectivityException> _clusterConnectivityExceptionValue;

    private readonly Optional<ForbiddenException> _forbiddenExceptionValue;

    private readonly Optional<InternalServerErrorException> _internalServerErrorExceptionValue;

    private readonly Optional<ServiceUnavailableException> _serviceUnavailableExceptionValue;

    private readonly Optional<TooManyRequestsException> _tooManyRequestsExceptionValue;

    private readonly Optional<UnauthorizedException> _unauthorizedExceptionValue;

    private readonly Optional<UnknownTopicOrPartitionException> _unknownTopicOrPartitionExceptionValue;

    private CreateTopicError(Optional<BadRequestException> badRequestExceptionValue,
        Optional<ClusterConnectivityException> clusterConnectivityExceptionValue,
        Optional<ForbiddenException> forbiddenExceptionValue,
        Optional<InternalServerErrorException> internalServerErrorExceptionValue,
        Optional<ServiceUnavailableException> serviceUnavailableExceptionValue,
        Optional<TooManyRequestsException> tooManyRequestsExceptionValue,
        Optional<UnauthorizedException> unauthorizedExceptionValue,
        Optional<UnknownTopicOrPartitionException> unknownTopicOrPartitionExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _badRequestExceptionValue = badRequestExceptionValue;
        _clusterConnectivityExceptionValue = clusterConnectivityExceptionValue;
        _forbiddenExceptionValue = forbiddenExceptionValue;
        _internalServerErrorExceptionValue = internalServerErrorExceptionValue;
        _serviceUnavailableExceptionValue = serviceUnavailableExceptionValue;
        _tooManyRequestsExceptionValue = tooManyRequestsExceptionValue;
        _unauthorizedExceptionValue = unauthorizedExceptionValue;
        _unknownTopicOrPartitionExceptionValue = unknownTopicOrPartitionExceptionValue;
    }

    private static CreateTopicError AsBadRequestException(BadRequestException value) =>
        new(
            Optional<BadRequestException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateTopicError AsClusterConnectivityException(ClusterConnectivityException value) =>
        new(
            default,
            Optional<ClusterConnectivityException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateTopicError AsForbiddenException(ForbiddenException value) =>
        new(
            default,
            default,
            Optional<ForbiddenException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static CreateTopicError AsInternalServerErrorException(InternalServerErrorException value) =>
        new(
            default,
            default,
            default,
            Optional<InternalServerErrorException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static CreateTopicError AsServiceUnavailableException(ServiceUnavailableException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<ServiceUnavailableException>.Some(value),
            default,
            default,
            default,
            default);

    private static CreateTopicError AsTooManyRequestsException(TooManyRequestsException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<TooManyRequestsException>.Some(value),
            default,
            default,
            default);

    private static CreateTopicError AsUnauthorizedException(UnauthorizedException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnauthorizedException>.Some(value),
            default,
            default);

    private static CreateTopicError AsUnknownTopicOrPartitionException(UnknownTopicOrPartitionException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<UnknownTopicOrPartitionException>.Some(value),
            default);

    private static CreateTopicError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value) =>
        _badRequestExceptionValue.TryGetValue(out value);

    public bool TryGetClusterConnectivityException([NotNullWhen(true)] out ClusterConnectivityException? value) =>
        _clusterConnectivityExceptionValue.TryGetValue(out value);

    public bool TryGetForbiddenException([NotNullWhen(true)] out ForbiddenException? value) =>
        _forbiddenExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerErrorException([NotNullWhen(true)] out InternalServerErrorException? value) =>
        _internalServerErrorExceptionValue.TryGetValue(out value);

    public bool TryGetServiceUnavailableException([NotNullWhen(true)] out ServiceUnavailableException? value) =>
        _serviceUnavailableExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value) =>
        _tooManyRequestsExceptionValue.TryGetValue(out value);

    public bool TryGetUnauthorizedException([NotNullWhen(true)] out UnauthorizedException? value) =>
        _unauthorizedExceptionValue.TryGetValue(out value);

    public bool TryGetUnknownTopicOrPartitionException([NotNullWhen(true)] out UnknownTopicOrPartitionException? value) =>
        _unknownTopicOrPartitionExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<BadRequestException, TResult> onBadRequestException,
        Func<ClusterConnectivityException, TResult> onClusterConnectivityException,
        Func<ForbiddenException, TResult> onForbiddenException,
        Func<InternalServerErrorException, TResult> onInternalServerErrorException,
        Func<ServiceUnavailableException, TResult> onServiceUnavailableException,
        Func<TooManyRequestsException, TResult> onTooManyRequestsException,
        Func<UnauthorizedException, TResult> onUnauthorizedException,
        Func<UnknownTopicOrPartitionException, TResult> onUnknownTopicOrPartitionException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBadRequestException(out var badRequestExceptionValue) => onBadRequestException(
                badRequestExceptionValue),
            _ when TryGetClusterConnectivityException(
                out var clusterConnectivityExceptionValue) => onClusterConnectivityException(
                clusterConnectivityExceptionValue),
            _ when TryGetForbiddenException(out var forbiddenExceptionValue) => onForbiddenException(
                forbiddenExceptionValue),
            _ when TryGetInternalServerErrorException(
                out var internalServerErrorExceptionValue) => onInternalServerErrorException(
                internalServerErrorExceptionValue),
            _ when TryGetServiceUnavailableException(
                out var serviceUnavailableExceptionValue) => onServiceUnavailableException(
                serviceUnavailableExceptionValue),
            _ when TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue) => onTooManyRequestsException(
                tooManyRequestsExceptionValue),
            _ when TryGetUnauthorizedException(out var unauthorizedExceptionValue) => onUnauthorizedException(
                unauthorizedExceptionValue),
            _ when TryGetUnknownTopicOrPartitionException(
                out var unknownTopicOrPartitionExceptionValue) => onUnknownTopicOrPartitionException(
                unknownTopicOrPartitionExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateTopicError)} holds no value.")
        };

    public void Match(Action<BadRequestException> onBadRequestException,
        Action<ClusterConnectivityException> onClusterConnectivityException,
        Action<ForbiddenException> onForbiddenException,
        Action<InternalServerErrorException> onInternalServerErrorException,
        Action<ServiceUnavailableException> onServiceUnavailableException,
        Action<TooManyRequestsException> onTooManyRequestsException,
        Action<UnauthorizedException> onUnauthorizedException,
        Action<UnknownTopicOrPartitionException> onUnknownTopicOrPartitionException,
        Action<RawError> otherwise)
    {
        if (TryGetBadRequestException(out var badRequestExceptionValue)) onBadRequestException(
            badRequestExceptionValue);
        else if (TryGetClusterConnectivityException(
            out var clusterConnectivityExceptionValue)) onClusterConnectivityException(
            clusterConnectivityExceptionValue);
        else if (TryGetForbiddenException(out var forbiddenExceptionValue)) onForbiddenException(
            forbiddenExceptionValue);
        else if (TryGetInternalServerErrorException(
            out var internalServerErrorExceptionValue)) onInternalServerErrorException(
            internalServerErrorExceptionValue);
        else if (TryGetServiceUnavailableException(
            out var serviceUnavailableExceptionValue)) onServiceUnavailableException(serviceUnavailableExceptionValue);
        else if (TryGetTooManyRequestsException(out var tooManyRequestsExceptionValue)) onTooManyRequestsException(
            tooManyRequestsExceptionValue);
        else if (TryGetUnauthorizedException(out var unauthorizedExceptionValue)) onUnauthorizedException(
            unauthorizedExceptionValue);
        else if (TryGetUnknownTopicOrPartitionException(
            out var unknownTopicOrPartitionExceptionValue)) onUnknownTopicOrPartitionException(
            unknownTopicOrPartitionExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateTopicError)} holds no value.");
    }

    private static Task<CreateTopicError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<BadRequestException>().As(AsBadRequestException),
            401 => response.Json<UnauthorizedException>().As(AsUnauthorizedException),
            403 => response.Json<ForbiddenException>().As(AsForbiddenException),
            404 => response.Json<UnknownTopicOrPartitionException>().As(AsUnknownTopicOrPartitionException),
            409 => response.Json<ClusterConnectivityException>().As(AsClusterConnectivityException),
            429 => response.Json<TooManyRequestsException>().As(AsTooManyRequestsException),
            500 => response.Json<InternalServerErrorException>().As(AsInternalServerErrorException),
            503 => response.Json<ServiceUnavailableException>().As(AsServiceUnavailableException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateTopicError> Response { get; } = new(Create);
}
