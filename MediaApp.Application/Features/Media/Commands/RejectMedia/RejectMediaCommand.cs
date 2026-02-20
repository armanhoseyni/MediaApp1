using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Commands.RejectMedia
{
    public record RejectMediaCommand(
      Guid MediaId,
      string Reason
  ) : IRequest;
}
