namespace TsSecurity.Application.DTOs
{
    public class Response<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public Response(bool isSuccess, string message, T data)
        {
            IsSuccess = isSuccess;
            Message = message;
            Data = data;
        }

        public static Response<T> Success(T payload, string message)
        {
            return new Response<T>(true, message, payload);
        }

        public static Response<T> Failure(string message)
        {
            return new Response<T>(false, message, default!);
        }
    }
}