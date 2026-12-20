/// <summary>
/// Các pha trong một ngày game. Vòng lặp:
/// Morning -> Day -> Dusk -> Night -> Summary -> (ngày mới) Morning
/// </summary>
public enum GamePhase
{
    // Sáng — Lập kế hoạch (màn hình tạm dừng, người chơi tự bấm "Bắt đầu ngày")
    Morning,

    // Ban ngày — Thực hiện (real-time)
    Day,

    // Chiều tối — Chuẩn bị (real-time)
    Dusk,

    // Ban đêm — Phòng thủ (real-time)
    Night,

    // Sáng hôm sau — Tổng kết (màn hình tạm dừng, người chơi tự bấm "Sang ngày mới")
    Summary
}
