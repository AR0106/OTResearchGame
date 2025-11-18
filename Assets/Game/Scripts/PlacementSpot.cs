using UnityEngine;

public class PlacementSpot : MonoBehaviour
{
    private AudioSource _source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _source = GetComponentInChildren<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {}

    private void OnEnable()
    {
        _source.Play();
    }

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
