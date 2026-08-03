using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Service.Infra
{
    public static class Response
    {
        private static Response<T> Ok<T>(string message, T data = default)
           => new Response<T>(data, message, true);

        private static Response<T> Fail<T>(string message, T data = default)
            => new Response<T>(data, message, false);

        public static Response<T> Get<T>(string status = StatusType.OK)
        {
            if (status == StatusType.OK)
                return Ok<T>(status);

            return Fail<T>(status);
        }

        public static Response<T> Get<T>(T data, string message = StatusType.OK)
            => Ok(message, data);
    }

    public class Response<T>
    {
        public Response(T data, string msg, bool success)
        {
            Data = data;
            Message = msg ?? string.Empty;
            Success = success;
        }

        public T Data { get; set; }
        public string Message { get; set; }
        public bool Success { get; set; }
    }

}
