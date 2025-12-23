using UnityEngine;
using UnityEngine.UI;

public class DigitSpeedDisplay : MonoBehaviour
{
    public SpeedometerGauge speedometerGauge;
    public Text speedText;

    [Range(0f, 260f)]
    public float speedValue;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        speedValue = speedometerGauge.GetSpeed();
        speedText.text = speedValue.ToString();
    }
}
