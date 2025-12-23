using UnityEngine;

public class MultiMaterialScroller : MonoBehaviour
{
    [Header("Targets")]
    public Renderer[] targetRenderers; // road, left_lane, right_lane

    [Header("Speed")]
    public float vehicleSpeed;
    public float speedFactor = 0.008f;

    private Material[] mats;
    private float offset;

    public SpeedometerGauge speedometer;
    void Start()
    {
        mats = new Material[targetRenderers.Length];

        for (int i = 0; i < targetRenderers.Length; i++)
        {
            mats[i] = targetRenderers[i].material; // instance riêng
        }
    }

    void Update()
    {
        vehicleSpeed = speedometer.GetSpeed();
        offset -= vehicleSpeed * speedFactor * Time.deltaTime;
        offset %= 1f;

        for (int i = 0; i < mats.Length; i++)
        {
            mats[i].SetTextureOffset("_MainTex", new Vector2(0, offset));
        }
    }
}