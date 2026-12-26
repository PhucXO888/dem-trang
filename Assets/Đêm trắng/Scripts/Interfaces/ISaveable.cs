/// <summary>
/// Hợp đồng chung cho mọi đối tượng có thể lưu/tải trạng thái.
/// Save System chỉ cần duyệt các ISaveable, gọi CaptureState() để lưu
/// và RestoreState(json) để khôi phục — không cần biết class cụ thể.
/// </summary>
public interface ISaveable
{
    /// <summary>Mã định danh duy nhất của đối tượng trong file save.</summary>
    string SaveId { get; }

    /// <summary>Chụp trạng thái hiện tại thành chuỗi JSON.</summary>
    string CaptureState();

    /// <summary>Khôi phục trạng thái từ chuỗi JSON đã lưu.</summary>
    void RestoreState(string stateJson);
}