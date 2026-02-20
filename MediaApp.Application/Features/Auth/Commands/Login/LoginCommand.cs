using MediaApp.Application.Features.Auth.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Auth.Commands.Login
{

    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<AuthResponseDto>;
}
