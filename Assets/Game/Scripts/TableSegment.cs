using System.Collections.Generic;
using UnityEngine;

public class TableSegment : MonoBehaviour
{
    [SerializeField]
    public List<GameObject> placements = new List<GameObject>();

    [SerializeField]
    public PlacementManager placementManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    private void OnDisable()
    {
        placementManager.possibleLocations.RemoveAll(item => placements.Contains(item));
    }

    private void OnEnable()
    {
        placementManager.possibleLocations.AddRange(placements);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
