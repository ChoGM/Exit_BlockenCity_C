using UnityEngine;

public enum CameraDir
{
    Front = 0,
    Right = 1,
    Back = 2,
    Left = 3
}

public class SimpleCinematicCamera : MonoBehaviour
{
    [Header("Tetris Controller")]
    public TetrisController tetrisController;

    [Header("Camera")]
    public Camera targetCamera;
    public Transform pivot;

    [Header("Camera Rotation")]
    [SerializeField, Min(0.01f)]
    private float rotationDuration = 0.3f;

    [SerializeField]
    private bool invertRotationDirection = false;

    public CameraDir currentDir = CameraDir.Front;

    private float currentYaw;
    private float startYaw;
    private float targetYaw;

    private float elapsedTime;
    private float activeDuration;

    private bool isRotating;

    private float YawSign =>
        invertRotationDirection ? -1f : 1f;

    private void Start()
    {
        if (!ApplyCameraSetting())
        {
            enabled = false;
            return;
        }

        NotifyDirChanged();
    }

    private void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGamePaused())
        {
            return;
        }

        HandleInput();
        UpdateRotation();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            ChangeDirection(-1);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ChangeDirection(1);
        }
    }

    private void ChangeDirection(int step)
    {
        currentDir = (CameraDir)(
            ((int)currentDir + step + 4) % 4
        );

        BeginRotation(step);
        NotifyDirChanged();
    }

    private void BeginRotation(int step)
    {
        startYaw = currentYaw;

        float desiredYaw = (int)currentDir * 90f * YawSign;

        // 현재 각도에서 목표 방향까지 최단 회전 거리 계산
        float delta = Mathf.DeltaAngle(currentYaw, desiredYaw);

        // 정확히 180도 차이인 경우 입력 방향을 우선
        if (Mathf.Abs(Mathf.Abs(delta) - 180f) < 0.001f)
        {
            delta = 180f * step * YawSign;
        }

        targetYaw = startYaw + delta;
        elapsedTime = 0f;

        if (Mathf.Abs(delta) < 0.001f)
        {
            FinishRotation();
            return;
        }

        // 90도 기준 회전 시간에 남은 회전 거리를 반영
        activeDuration = Mathf.Max(
            0.01f,
            rotationDuration * Mathf.Abs(delta) / 90f
        );

        isRotating = true;
    }

    private void UpdateRotation()
    {
        if (!isRotating)
            return;

        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(
            elapsedTime / activeDuration
        );

        // Ease-Out-Cubic
        float easedT = 1f - Mathf.Pow(1f - t, 3f);

        currentYaw = Mathf.Lerp(
            startYaw,
            targetYaw,
            easedT
        );

        pivot.localRotation =
            Quaternion.Euler(0f, currentYaw, 0f);

        if (t >= 1f)
        {
            FinishRotation();
        }
    }

    private void FinishRotation()
    {
        currentYaw = Mathf.Repeat(targetYaw, 360f);

        pivot.localRotation =
            Quaternion.Euler(0f, currentYaw, 0f);

        isRotating = false;
    }

    private bool ApplyCameraSetting()
    {
        if (TetrisManager.Instance == null)
        {
            Debug.LogError("[Camera] TetrisManager가 없습니다.");
            return false;
        }

        StageSettingPreset preset =
            TetrisManager.Instance.CurrentSettingPreset;

        if (preset == null)
        {
            Debug.LogError("[Camera] 현재 StageSettingPreset이 없습니다.");
            return false;
        }

        if (targetCamera == null)
        {
            targetCamera = GetComponent<Camera>();
        }

        if (pivot == null || targetCamera == null)
        {
            Debug.LogError("[Camera] Pivot 또는 Camera가 설정되지 않았습니다.");
            return false;
        }

        if (targetCamera.transform.parent != pivot)
        {
            Debug.LogError("[Camera] Camera는 Pivot의 자식이어야 합니다.");
            return false;
        }

        // Pivot 위치 및 초기 방향 적용
        pivot.position = preset.pivotPosition;

        currentYaw = (int)currentDir * 90f * YawSign;
        startYaw = currentYaw;
        targetYaw = currentYaw;

        pivot.localRotation =
            Quaternion.Euler(0f, currentYaw, 0f);

        // 카메라 기본 위치 및 촬영 각도 적용
        targetCamera.transform.localPosition =
            preset.cameraLocalPosition;

        targetCamera.transform.localRotation =
            Quaternion.Euler(preset.cameraLocalRotation);

        targetCamera.orthographicSize =
            preset.orthographicSize;

        Debug.Log($"[Camera] Preset {preset.presetID} 적용 완료");

        return true;
    }

    private void NotifyDirChanged()
    {
        if (tetrisController != null)
        {
            tetrisController.SetCameraDir(currentDir);
        }
    }
}
