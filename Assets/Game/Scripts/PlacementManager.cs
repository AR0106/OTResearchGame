using Meta.XR.ImmersiveDebugger;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlacementManager : MonoBehaviour
{
    [SerializeField]
    public List<GameObject> possibleLocations = new List<GameObject>();

    [SerializeField]
    public TMP_Text scoreText;

    [SerializeField]
    public TMP_Text avgScoreText;

    [SerializeField] 
    public TMP_Text timerText;

    [SerializeField]
    public GameObject placementCapsule;

    [SerializeField]
    public float timer = 10.0f;

    private static int _score = 0;

    private List<float> _scoreTimes = new List<float>();

    [DebugMember(Category = "Game", Min = 0, Tweakable = true)]
    public static int Score
    {
        get { return _score; }
        set { 
            _score = value;
            OnScoreChanged?.Invoke(_score);
        }
    }

    public delegate void ScoreChanged(int newScore);
    public static event ScoreChanged OnScoreChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OnScoreChanged += (newScore) => {
            scoreText.text = "Score: " + newScore.ToString();
            _scoreTimes.Add(timer);

            float avgScoreTime = _scoreTimes.Sum() / _scoreTimes.Count;
            avgScoreText.text = "Avg Time: " + Math.Round(avgScoreTime, 1).ToString() + " Sec";

            ProgressGame();
        };
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
            timerText.text = Math.Round(timer, 1).ToString() + " Sec";
        } else {
            ProgressGame();
        }
    }

    public void ProgressGame()
    {
        ResetPlacementCapsule(placementCapsule);
        ResetBaskets();
        SelectNextBasket();
        timer = 10.0f;
    }

    public void ResetBaskets()
    {
        foreach (var location in possibleLocations)
        {
            location.SetActive(false);
        }
    }

    public void SelectNextBasket()
    {
        System.Random random = new System.Random();

        int index = random.Next(possibleLocations.Count - 1);
        possibleLocations[index].SetActive(true);
    }

    public static void ResetPlacementCapsule(GameObject _placementCapsule)
    {
        _placementCapsule.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        _placementCapsule.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        _placementCapsule.transform.rotation = new Quaternion(0.0f, 90.0f, 0.0f, 1.0f);
        _placementCapsule.transform.position = new Vector3(0.0f, 1.064f, 1.21085f);
    }
}
