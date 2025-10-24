using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs
{
    public class BaseResponse<T>
    {
        public bool Success { get; set; } = true;  // ← ESTA propiedad debe estar definida
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string StatusCode { get; set; } = "200";

        public static BaseResponse<T> Ok(T data, string message = "Operación exitosa.")
        {
            return new BaseResponse<T> { Success = true, Message = message, Data = data, StatusCode = "200" };
        }

        public static BaseResponse<T> SuccessMessage(string message = "Operación exitosa.")
        {
            return new BaseResponse<T> { Success = true, Message = message, StatusCode = "200" };
        }

        public static BaseResponse<T> Error(string message = "Ocurrió un error.", string statusCode = "400")
        {
            return new BaseResponse<T> { Success = false, Message = message, StatusCode = statusCode };
        }
    }
}
