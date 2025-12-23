using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SpeedometerGauge : MonoBehaviour
{
    public Transform speedNeedle;
    public Image gaugeSpeedRing;

    [Range(0f, 260f)]
    public float speedValue;

    private float currentSpeed = 0f;
    private float lastSpeed = -1f;
    private Coroutine speedRoutine;

    private float minInput = 0f;
    private float maxInput = 260f;
    private float minZAngle = 74.5f;
    private float maxZAngle = -173f;

    private float minFill = 0.158f;
    private float maxFill = 0.848f;

    private const float totalDuration = 0.3f;

    public float GetSpeed()
    {
        return speedValue;
    }
    void Update()
    {
        if (!Mathf.Approximately(speedValue, lastSpeed))
        {
            SetSpeed(speedValue);
            lastSpeed = speedValue;
        }

        UpdateNeedleRotation(currentSpeed);
    }

    public void SetSpeed(float newSpeed)
    {
        newSpeed = Mathf.Clamp(newSpeed, minInput, maxInput);

        if (speedRoutine != null)
            StopCoroutine(speedRoutine);

        speedRoutine = StartCoroutine(AnimateSpeed(currentSpeed, newSpeed));
    }

    private IEnumerator AnimateSpeed(float from, float to)
    {
        float elapsed = 0f;
        float delta = Mathf.Abs(to - from);
        float direction = Mathf.Sign(to - from);

        if (delta == 0f)
            yield break;

        while (elapsed < totalDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / totalDuration);

            float steppedValue = Mathf.Round(from + direction * delta * t);
            currentSpeed = steppedValue;

            yield return null;
        }

        currentSpeed = to;
    }

    private void UpdateNeedleRotation(float value)
    {
        float t = Mathf.InverseLerp(minInput, maxInput, value);

        if (speedNeedle != null)
        {
            float rawAngle = Mathf.Lerp(minZAngle, maxZAngle, t);

            speedNeedle.localRotation = Quaternion.Euler(0f, 0f, rawAngle);
        }

        if (gaugeSpeedRing != null)
        {
            float rawFill = Mathf.Lerp(minFill, maxFill, t);
            if (t == 1f || t == 0f)
            {
                rawFill = t;
            }
            gaugeSpeedRing.fillAmount = rawFill;
        }
    }
}
