using System.Diagnostics;

namespace ShoeStore.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

        private string? ErrorId { get; set; }
        public string? Error
        {
            get => ErrorId;
            set
            {
                ErrorId = value;
                if (ErrorId != null)
                {
                    if (ErrorId.Equals("InternalServerError", StringComparison.OrdinalIgnoreCase))
                    {
                        ErrorId = "Internal Server Error";
                    }
                    else if (ErrorId.Equals("NotFound", StringComparison.OrdinalIgnoreCase))
                    {
                        ErrorId = "Not Found";
                    }
                }
            }
        }
    }
}