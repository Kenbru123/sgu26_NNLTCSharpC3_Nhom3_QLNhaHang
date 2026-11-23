namespace Restaurant.Application.Exceptions;

// Dùng khi người dùng tạo khu vực trùng tên với khu vực hiện có.
public sealed class DuplicateKhuVucNameException : Exception
{
    public DuplicateKhuVucNameException(string name, Exception? innerException = null)
        : base($"Khu vực '{name}' đã tồn tại.", innerException)
    {
    }
}
