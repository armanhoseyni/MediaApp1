using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Commands.ApproveMedia
{
    public record ApproveMediaCommand(Guid MediaId) : IRequest;
}
