using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Common.Behaviors
{
    public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
            => _logger = logger;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogInformation(
                "[START] Handling {RequestName} | Payload: {@Request}",
                requestName, request);

            try
            {
                var response = await next();

                _logger.LogInformation(
                    "[END] Handled {RequestName} successfully",
                    requestName);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[ERROR] {RequestName} failed: {Message}",
                    requestName, ex.Message);
                throw;
            }
        }
    }
}
