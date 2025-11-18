using Meta.XR.ImmersiveDebugger;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PlacementManager : MonoBehaviour
{
    [SerializeField]
    public List<GameObject> possibleLocations = new List<GameObject>();

    [SerializeField]
    public TMP_Text scoreText;

    [SerializeField]
    public TMP_Text missedText;

    [SerializeField]
    public TMP_Text avgScoreText;

    [SerializeField]
    public TMP_Text timerText;

    [SerializeField]
    public GameObject placementCapsule;

    [SerializeField]
    public AudioSource scoreAudioSource;

    [SerializeField]
    public AudioSource missAudioSource;

    [SerializeField]
    public static float allowedTimePerScore = 10.0f;

    private float _timer;

    private static int _score = 0;

    private static int _missed = 0;

    private List<float> _scoreTimes = new List<float>();

    [DebugMember(Category = "Game", Min = 0, Tweakable = true)]
    public static int Score
    {
        get { return _score; }
        set
        {
            _score = value;
            OnScoreChanged?.Invoke(_score);
        }
    }

    public delegate void ScoreChanged(int newScore);
    public static event ScoreChanged OnScoreChanged;

    void Start()
    {
        _timer = allowedTimePerScore;

        OnScoreChanged += (newScore) =>
        {
            scoreText.text = "Score: " + newScore.ToString();
            _scoreTimes.Add(_timer);

            float avgScoreTime = _scoreTimes.Select(t => allowedTimePerScore - t).Average();
            avgScoreText.text = "Avg Time: " + Math.Round(avgScoreTime, 1).ToString() + " Sec";

            scoreAudioSource.Play();

            ProgressGame();
        };

        ProgressGame();
    }

    void Update()
    {
        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
            timerText.text = Math.Round(_timer, 1).ToString() + " Sec";
        }
        else
        {
            missAudioSource.Play();

            _missed++;
            missedText.text = "Missed: " + _missed;

            ProgressGame();
        }
    }

    public void ProgressGame()
    {
        StartCoroutine(ResetPlacementCapsule(placementCapsule));
        ResetBaskets();
        SelectNextBasket();
        _timer = allowedTimePerScore;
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
        int index = random.Next(possibleLocations.Count);
        possibleLocations[index].SetActive(true);
    }

    public static IEnumerator ResetPlacementCapsule(GameObject _placementCapsule)
    {
        _placementCapsule.SetActive(false);

        yield return new WaitForFixedUpdate();

        Rigidbody rb = _placementCapsule.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        _placementCapsule.transform.position = new Vector3(0.0f, 0.9f, 0.8f);
        _placementCapsule.transform.rotation = Quaternion.Euler(0.0f, 90.0f, 0.0f);

        _placementCapsule.SetActive(true);
    }
}