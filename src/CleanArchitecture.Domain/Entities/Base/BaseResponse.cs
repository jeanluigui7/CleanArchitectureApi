namespace CleanArchitecture.Domain.Entities.Base
{
    public enum MessageType { Info, Success, Warning, Error }

    public sealed class BaseResponse<T>
    {
        public int Code { get; set; }          
        public T? Payload { get; set; }
        public string? Message { get; set; }
        public MessageType TypeMessage { get; set; } = MessageType.Success;

        public static BaseResponse<T> Ok(T payload, string? message = null) =>
            new() { Code = 0, Payload = payload, Message = message, TypeMessage = MessageType.Success };

        public static BaseResponse<T> Fail(string message, int code = 1, MessageType type = MessageType.Error) =>
            new() { Code = code, Message = message, TypeMessage = type };
    }

}
