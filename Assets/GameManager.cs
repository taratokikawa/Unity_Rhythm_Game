using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public AudioSource song;
    public bool startPlaying;
    public NoteScript theBS;
    public static GameManager instance;

    public int currentScore;
    public int scorePerNote = 50;
    public int scorePerOkNote = 100;
    public int scorePerPerfectNote = 150;

    public TMP_Text scoreText;
    public TMP_Text multiText;
    public TMP_Text timingText;

    public int currentMultiplier;
    public int multiplierTracker;
    public int[] multiplierThresholds;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        scoreText.text = "Score: \n0";
        multiText.text = "Multiplier: \nx0";
        timingText.text = "Press any button";
        FadeOut(timingText);

        currentMultiplier = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if(!startPlaying)
        {
            if(Input.anyKeyDown)
            {
                startPlaying = true;
                theBS.started = true;

                song.Play();
            }
        }
    }

    public void NoteHit()
    {
        Debug.Log("Hit on time");
        if(currentMultiplier - 1 < multiplierThresholds.Length)
        {
            multiplierTracker++;
            if(multiplierThresholds[currentMultiplier-1] <= multiplierTracker)
            {
                multiplierTracker = 0;
                currentMultiplier++;
            }
        }

        multiText.text = "Multiplier: \nx" + currentMultiplier;
        currentScore += scorePerNote * currentMultiplier;
        scoreText.text = "Score: \n" + currentScore;
    }

    public void BadHit()
    {
        currentScore += scorePerNote * currentMultiplier;
        Opaque(timingText);
        timingText.text = "Bad";
        FadeOut(timingText);
        NoteHit();
    }

    public void OkHit()
    {
        currentScore += scorePerOkNote * currentMultiplier;
        Opaque(timingText);
        timingText.text = "Good";
        FadeOut(timingText);
        NoteHit();
    }

    public void PerfectHit()
    {
        currentScore += scorePerPerfectNote * currentMultiplier;
        Opaque(timingText);
        timingText.text = "Perfect";
        FadeOut(timingText);
        NoteHit();
    }

    public void NoteMiss()
    {
        Debug.Log("Missed");
        currentMultiplier = 1;
        multiplierTracker = 0;
        multiText.text = "Multiplier: \nx" + currentMultiplier;
        currentScore += scorePerNote * currentMultiplier;
        scoreText.text = "Score: \n" + currentScore;
    }

    public void FadeOut(TMP_Text x)
    {
        x.CrossFadeAlpha(0, 0.3f, false);
    }
    public void Opaque(TMP_Text x)
    {
        x.CrossFadeAlpha(1, 0.001f, true);
    }
}
