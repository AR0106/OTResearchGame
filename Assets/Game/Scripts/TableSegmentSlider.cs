using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TableSegmentSlider : MonoBehaviour
{
    [SerializeField]
    public Slider selectionSlider;

    [SerializeField]
    public TMP_Text segmentLabel;

    [SerializeField]
    public PlacementManager placementManager;

    [SerializeField]
    public GameObject front;

    [SerializeField]
    public GameObject leftSide;

    [SerializeField]
    public GameObject rightSide;

    [SerializeField]
    public GameObject back;

    private enum TableSegment
    {
        Front = 1,
        Side = 2,
        Back = 3
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectionSlider.onValueChanged.AddListener(OnValueChange);

        front.SetActive(true);
        rightSide.SetActive(false);
        leftSide.SetActive(false);
        back.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnValueChange(float value)
    {
        switch ((TableSegment)((int)value))
        {
            case TableSegment.Front:
                front.SetActive(true);
                rightSide.SetActive(false);
                leftSide.SetActive(false);
                back.SetActive(false);
                segmentLabel.text = "Front";
                break;

            case TableSegment.Side:
                front.SetActive(true);
                rightSide.SetActive(true);
                leftSide.SetActive(true);
                back.SetActive(false);
                segmentLabel.text = "Side";
                break;

            case TableSegment.Back:
                front.SetActive(true);
                rightSide.SetActive(true);
                leftSide.SetActive(true);
                back.SetActive(true);
                segmentLabel.text = "Back";
                break;
        }

        placementManager.ProgressGame();
    }
}
