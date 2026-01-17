using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public float gameTime = 30f;
    public TextMeshProUGUI timerText;
    
    private float timeLeft;

    // Start is called before the first frame update
    void Start()
    {
        timeLeft = gameTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft < 0)
                timeLeft = 0;
        }

        if (timerText != null)
        {
            timerText.text = "Time Left: " + timeLeft.ToString("F1");
        }
    }
}
