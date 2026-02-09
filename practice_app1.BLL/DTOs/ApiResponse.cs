namespace practice_app1.BLL.DTOs;

public class ApiResponse<T> where T : class
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public IEnumerable<string>? Errors { get; set; }

    private ApiResponse(bool isSuccess, T? data, string? message, IEnumerable<string>? errors)
    {
        this.IsSuccess = isSuccess;
        this.Data = data;
        this.Message = message;
        this.Errors = errors;
    }


    public static ApiResponse<T> Success(T data, string? message = null)
    {
        return new ApiResponse<T>(true, data, message, null);
    }

    public static ApiResponse<T> Failed(T? data = null, string? message = null, IEnumerable<string>? errors = null)
    {
        return new ApiResponse<T>(false, data, message, errors);
    }
}