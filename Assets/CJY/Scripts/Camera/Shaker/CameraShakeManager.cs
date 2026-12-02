
using System;
using UnityEngine;

public enum CameraShakeType
{
    Light,
    LineClear,
    Explosion,
    StoryImpact,
    Heavy
}

[Serializable]
public class CameraShakePreset
{
    public CameraShakeType type;

    [Header("흔들림 범위")]
    [Min(0f)]
    public float range = 0.05f;

    [Header("지속 시간")]
    [Min(0.01f)]
    public float duration = 0.25f;

    [Header("흔들림 속도")]
    [Min(0.01f)]
    public float frequency = 15f;
}

[DefaultExecutionOrder(1000)]
public class CameraShakeManager : MonoBehaviour
{
    public static CameraShakeManager Instance
    {
        get;
        private set;
    }

    [Header("Shake Presets")]
    [SerializeField]
    private CameraShakePreset[] presets;

    [Header("Debug")]
    [SerializeField]
    private bool enableDebugKeys = false;

    private bool isShaking;
    private bool hasBasePosition;

    private Vector3 baseLocalPosition;
    private Vector2 randomOffset;

    private float elapsedTime;
    private float currentRange;
    private float currentDuration;
    private float currentFrequency;

    private int lastSampleIndex;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }

        Instance = this;
    }

    private void OnDisable()
    {
        StopShake();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (!enableDebugKeys)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            Play(CameraShakeType.Light);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            Play(CameraShakeType.LineClear);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            Play(CameraShakeType.Explosion);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            Play(CameraShakeType.StoryImpact);

        if (Input.GetKeyDown(KeyCode.Alpha5))
            Play(CameraShakeType.Heavy);
    }

    private void LateUpdate()
    {
        if (!isShaking)
            return;

        // 흔들림을 적용하기 전 기본 위치 저장
        if (!hasBasePosition)
        {
            baseLocalPosition = transform.localPosition;
            hasBasePosition = true;
        }

        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= currentDuration)
        {
            StopShake();
            return;
        }

        // Frequency에 따라 랜덤 위치 변경
        int sampleIndex = Mathf.FloorToInt(
            elapsedTime * currentFrequency
        );

        if (sampleIndex != lastSampleIndex)
        {
            randomOffset = UnityEngine.Random.insideUnitCircle;
            lastSampleIndex = sampleIndex;
        }

        // 시간이 지날수록 흔들림 감소
        float decay = 1f - elapsedTime / currentDuration;

        Vector3 offset = new Vector3(
            randomOffset.x,
            randomOffset.y,
            0f
        ) * currentRange * decay;

        // 카메라 화면 기준 상하좌우로 이동
        offset = transform.localRotation * offset;

        // 기본 위치를 기준으로 흔들림 적용
        transform.localPosition = baseLocalPosition + offset;
    }

    public void Play(CameraShakeType type)
    {
        CameraShakePreset preset = FindPreset(type);

        if (preset == null)
        {
            Debug.LogWarning(
                $"[CameraShake] {type} 프리셋이 없습니다."
            );

            return;
        }

        // 강한 흔들림이 재생 중이면 약한 흔들림 무시
        if (isShaking && preset.range < currentRange)
            return;

        StartShake(
            preset.range,
            preset.duration,
            preset.frequency
        );
    }

    // 기존 외부 호출 코드 호환용
    public void Play(
        float intensity,
        float duration,
        float frequency = 15f)
    {
        StartShake(
            intensity * 0.05f,
            duration,
            frequency
        );
    }

    private void StartShake(
        float range,
        float duration,
        float frequency)
    {
        if (!isActiveAndEnabled)
            return;

        currentRange = Mathf.Max(0f, range);
        currentDuration = Mathf.Max(0.01f, duration);
        currentFrequency = Mathf.Max(0.01f, frequency);

        elapsedTime = 0f;
        lastSampleIndex = -1;

        isShaking = true;
    }

    private void StopShake()
    {
        if (hasBasePosition)
        {
            transform.localPosition = baseLocalPosition;
        }

        isShaking = false;
        hasBasePosition = false;
        elapsedTime = 0f;
    }

    private CameraShakePreset FindPreset(CameraShakeType type)
    {
        if (presets == null)
            return null;

        foreach (CameraShakePreset preset in presets)
        {
            if (preset != null && preset.type == type)
                return preset;
        }

        return null;
    }
}
