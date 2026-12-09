using FluentValidation;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Identity.Domain;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

public sealed record DeviceInfo(string? Platform, string? Name);

public sealed record SendOtpRequest(string Phone);
/// <param name="ExpiresIn">Seconds the code stays valid.</param>
/// <param name="ResendAfter">Seconds before the app offers "send again".</param>
public sealed record SendOtpResponse(int ExpiresIn, int ResendAfter, int CodeLength);

public sealed record VerifyOtpRequest(string Phone, string Code, DeviceInfo? Device);
public sealed record GoogleSignInRequest(string IdToken, DeviceInfo? Device);
public sealed record RefreshRequest(string RefreshToken);

public sealed record AuthUserDto(string Id, string? Name, BatchRef? Batch);
public sealed record AuthResponse(string AccessToken, string RefreshToken, int ExpiresIn, bool IsNew, AuthUserDto User);
public sealed record TokenPairResponse(string AccessToken, string RefreshToken, int ExpiresIn);

public sealed class SendOtpRequestValidator : AbstractValidator<SendOtpRequest>
{
    public SendOtpRequestValidator()
    {
        RuleFor(x => x.Phone).NotEmpty().Must(p => BdPhone.Normalize(p) is not null)
            .WithMessage("Enter a valid Bangladesh mobile number.");
    }
}

public sealed class VerifyOtpRequestValidator : AbstractValidator<VerifyOtpRequest>
{
    public VerifyOtpRequestValidator()
    {
        RuleFor(x => x.Phone).NotEmpty().Must(p => BdPhone.Normalize(p) is not null)
            .WithMessage("Enter a valid Bangladesh mobile number.");
        RuleFor(x => x.Code).NotEmpty().Matches("^[0-9]{6}$").WithMessage("The code has 6 digits.");
        RuleFor(x => x.Device).SetValidator(new DeviceInfoValidator()!).When(x => x.Device is not null);
    }
}

public sealed class GoogleSignInRequestValidator : AbstractValidator<GoogleSignInRequest>
{
    public GoogleSignInRequestValidator()
    {
        RuleFor(x => x.IdToken).NotEmpty().MaximumLength(4096);
        RuleFor(x => x.Device).SetValidator(new DeviceInfoValidator()!).When(x => x.Device is not null);
    }
}

public sealed class RefreshRequestValidator : AbstractValidator<RefreshRequest>
{
    public RefreshRequestValidator() => RuleFor(x => x.RefreshToken).NotEmpty().MaximumLength(200);
}

public sealed class DeviceInfoValidator : AbstractValidator<DeviceInfo>
{
    public DeviceInfoValidator()
    {
        RuleFor(x => x.Platform).Must(p => p is null || Platforms.All.Contains(p)).WithMessage("Platform is web, android or ios.");
        RuleFor(x => x.Name).MaximumLength(100);
    }
}
