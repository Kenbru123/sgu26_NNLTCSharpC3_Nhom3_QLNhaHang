namespace Restaurant.Application.Exceptions;

// Dùng khi thao tác bàn tham chiếu tới khu vực không tồn tại.
public sealed class InvalidBanAreaException : Exception
{
    public InvalidBanAreaException(int areaId, Exception? innerException = null)
        : base($"Khu vực với mã {areaId} không tồn tại.", innerException)
    {
    }
}
