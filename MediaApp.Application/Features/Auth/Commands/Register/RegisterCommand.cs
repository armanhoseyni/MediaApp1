// ✅ CORRECT — no outer class wrapper
using MediaApp.Application.Features.Auth.DTOs;
using MediatR;

namespace MediaApp.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string FullName,
    string Email,
    string Password,
    string ConfirmPassword
) : IRequest<AuthResponseDto>;