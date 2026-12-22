namespace SmartFactory.Core.Enums
{
    public enum LineStatus : byte
    {
        Created = 0,        // Khởi tạo
        Active = 1,         // Sử dụng
        Maintenance = 2,    // Bảo trì
        Locked = 3          // Khoá
    }
}