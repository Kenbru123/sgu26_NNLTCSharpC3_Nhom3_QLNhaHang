namespace Restaurant.Application.Exceptions;

// Báo hiệu bàn đang có đơn hoặc lượt đặt còn hiệu lực nên không thể xóa/vô hiệu hóa.
public sealed class BanAnInUseException : Exception
{
    public BanAnInUseException()
        : base("Không thể đổi khu vực hoặc ngừng hoạt động khi bàn có đơn hàng hoặc lượt đặt còn hiệu lực.")
    {
    }
}
