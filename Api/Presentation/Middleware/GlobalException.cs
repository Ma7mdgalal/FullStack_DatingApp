using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Common.Models;
using Domain.Exceptions;

namespace Presentation.Middleware
{
    public class GlobalException
    {
        private readonly RequestDelegate _next;

        public GlobalException(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
               await _next(context);
            }
            catch(Exception ex)
            {
                await HandleExceptionAsync(context, ex);
                
            }
        }

        public async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = ex switch
            {
                NotFoundException notFound => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = notFound.Message
                    
                },
                BadRequestException badRequest => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = badRequest.Message
                },
                 UnauthorizedException unauthorized => new ErrorResponse
                {
                StatusCode = StatusCodes.Status401Unauthorized,
                Message    = unauthorized.Message
                },
            // fallback for any unhandled exception
            _ => new ErrorResponse
                {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message    = "An unexpected error occurred.",
                Details    = ex.Message // remove in production!
                }
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = response.StatusCode;
            await context.Response.WriteAsJsonAsync(response); 
        }
    
        

    }
}