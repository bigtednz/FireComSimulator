using UnityEngine;

public class WorldClock : MonoBehaviour
{
    public int hour = 8;
    public int minute = 0;
    public int second = 0;

    public float tickSpeed = 1f;

    private float timer;

    public string CurrentTime
    {
        get
        {
            return $"{hour:00}:{minute:00}:{second:00}";
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tickSpeed)
        {
            AdvanceTime();
            timer = 0;
        }
    }

    void AdvanceTime()
    {
        second++;

        if (second >= 60)
        {
            second = 0;
            minute++;
        }

        if (minute >= 60)
        {
            minute = 0;
            hour++;
        }

        if (hour >= 24)
        {
            hour = 0;
        }

        Debug.Log(CurrentTime);
    }
}