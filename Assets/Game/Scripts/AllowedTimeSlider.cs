using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AllowedTimeSlider : MonoBehaviour
{
    [SerializeField]
    public Slider allowedTimeSlider;

    [SerializeField]
    public TMP_Text allowedTimeLabel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allowedTimeSlider.onValueChanged.AddListener(delegate { OnAllowedTimeSliderChanged(); });
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnAllowedTimeSliderChanged()
    {
        PlacementManager.allowedTimePerScore = allowedTimeSlider.value / 2;

        allowedTimeLabel.text = PlacementManager.allowedTimePerScore.ToString("0.0") + "s";
    }
}
