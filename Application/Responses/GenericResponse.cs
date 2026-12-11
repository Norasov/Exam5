namespace Application.Responses;

public class GenericResponse<T>
{
    public bool Success { get; set; }
    public int Code { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; } = "";
    public List<string> Errors { get; set; } = [];

    public static GenericResponse<T> Ok(T data, string message = "Success", int code = 200) =>
        new() { Success = true, Code = code, Data = data, Message = message };

    public static GenericResponse<T> Fail(string message, int code = 400, List<string>? errors = null) =>
        new() { Success = false, Code = code, Message = message, Errors = errors ?? [message] };
}
