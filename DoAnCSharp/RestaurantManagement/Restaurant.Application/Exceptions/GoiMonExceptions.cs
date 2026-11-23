namespace Restaurant.Application.Exceptions;

// Lỗi nghiệp vụ khi phiếu gọi món hoặc chi tiết được yêu cầu không tồn tại.
public sealed class GoiMonNotFoundException : Exception
{
    public GoiMonNotFoundException(string message) : base(message)
    {
    }
}

// Lỗi nghiệp vụ khi trạng thái phiếu không cho phép thực hiện thao tác hiện tại.
public sealed class GoiMonConflictException : Exception
{
    public GoiMonConflictException(string message) : base(message)
    {
    }
}
