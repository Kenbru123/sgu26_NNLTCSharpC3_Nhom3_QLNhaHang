namespace Restaurant.Web.Models
{
    // Mang mã request để hỗ trợ tra cứu khi trang Web gặp lỗi.
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
