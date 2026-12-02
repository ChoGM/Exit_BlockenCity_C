using UnityEngine;

[System.Serializable]
public class StageSettingPreset
{
    [Header("Preset ID")]
    public int presetID;

    [Header("Tower Size")]
    public Vector3Int towerSize = new Vector3Int(4, 8, 4);

    [Header("Tower Layout")]
    public Vector3 layoutPosition = Vector3.zero;
    public Vector3 layoutScale = Vector3.one;

    [Header("Camera Pivot")]
    public Vector3 pivotPosition = new Vector3(1.5f, 3f, 1.5f);

    [Header("Camera Transform")]
    public Vector3 cameraLocalPosition = new Vector3(-4.5f, 3f, -4.5f);
    public Vector3 cameraLocalRotation = new Vector3(22.5f, 45f, 0f);

    [Header("Camera Orthographic Size")]
    public float orthographicSize = 6f;
}
