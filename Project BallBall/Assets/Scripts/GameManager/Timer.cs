using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 20.0f;
    public float rushStartTime = 10.0f;
    private float currentTime;

    private bool isTimerRunning = false;

    private ScoreSystem scoreCounter;

    void Start()
    {
        isTimerRunning = true;
        scoreCounter = GameObject.Find("GoalZone").GetComponent<ScoreSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isTimerRunning && GameOverManager.Instance.isGameOver == false)
        {
            if(timeRemaining > 0) //Count time down and display the per-second change
            {
                timeRemaining -= Time.deltaTime;
                float seconds = Mathf.FloorToInt(timeRemaining % 60);

                if(seconds != currentTime) 
                {
                    Debug.Log("Time Remaining: " + seconds);
                    UIManager.Instance.timerText.text = "Time: " + seconds;
                }
                

                if(seconds == rushStartTime && RushModeManager.Instance.isRushActive == false)
                {
                    RushModeManager.Instance.ActivateRushMode();
                }

                currentTime = seconds;
            }
            else
            {
                //end game on time out
                GameOverManager.Instance.GameOver();
                Debug.Log("TIME UP! Final Score: " + ScoreManager.Instance.currentScore);
                timeRemaining = 0.0f;
                isTimerRunning = false;
            }
        }
    }
}
