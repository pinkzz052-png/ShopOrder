using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ShopOrder.BLL.CustomException;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopOrder.BLL
{
    public class GlobalExceptionHandler (ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context,Exception ex, CancellationToken ct)
        {
            logger.LogError(ex, "An unhandled exception occurred.");
            // You can add more logic here, such as sending the exception details to a monitoring service.

            var (status, title) = ex switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found"),
                BusinessRuleException => (StatusCodes.Status400BadRequest, "Business Rule Violation"),
                InvalidOperationException => (StatusCodes.Status400BadRequest, "Invalid Operation"),
                _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            context.Response.StatusCode = status;

            if (status == StatusCodes.Status500InternalServerError)
            {
                // For internal server errors, you might want to log the exception details for further investigation.
                logger.LogError(ex, "An internal server error occurred.");
            }

            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == 500 ? "An unexpected error occurred. Please try again later." : ex.Message
            });

            return true; // Indicate that the exception has been handled.
        }
    }
}
