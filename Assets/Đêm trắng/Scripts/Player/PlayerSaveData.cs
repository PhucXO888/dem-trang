using System;

/// <summary>
/// Dữ liệu lưu trữ của nhân vật An.
/// Dùng [Serializable] để JsonUtility.ToJson / FromJson hoạt động.
/// </summary>
[Serializable]
public class PlayerSaveData
{
    // Vị trí và hướng xoay
    public float posX;
    public float posY;
    public float posZ;

    public float rotX;
    public float rotY;
    public float rotZ;
    public float rotW;

    // Chỉ số sinh tồn
    public float currentHealth;
    public float currentStamina;
}
