using UnityEngine;

public class PlacementSpot : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {}

    private void OnTriggerEnter(Collider collision)
    {
        Debug.Log("Collision detected with: " + collision.gameObject.name);

        if (collision.gameObject.name == "PlacementCapsule")
        {
            PlacementManager.Score += 1;
            Debug.Log("Score: " + PlacementManager.Score);
        }
    }
}
