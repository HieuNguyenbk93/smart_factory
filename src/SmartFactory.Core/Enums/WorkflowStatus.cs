namespace SmartFactory.Core.Enums
{
    public enum WorkflowStatus : byte
    {
        Draft = 0,          // Bản nháp
        Active = 1,         // Đang sử dụng
        Locked = 2,         // Khoá
    }
}