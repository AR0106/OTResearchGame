using UnityEngine;
using UnityEngine.UI;

public class ResetButton : MonoBehaviour
{
    [SerializeField]
    public Button resetButton;

    [SerializeField]
    public GameObject placementCapsule;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        resetButton.onClick.AddListener(OnResetButtonClicked);
    }

    public void OnResetButtonClicked()
    {
        Debug.Log("Reset button clicked!");
        PlacementManager.ResetPlacementCapsule(placementCapsule);
    }
}
