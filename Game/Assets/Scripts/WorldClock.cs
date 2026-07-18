using System;
using UnityEngine;

public class WorldClock : MonoBehaviour
{
    public enum SimulationSpeed
    {
        Paused = 0,
        Normal = 1,
        Fast = 5,
        VeryFast = 20,
        Maximum = 60
    }

    [Header("Starting Date and Time")]
    [SerializeField] private int startYear = 2026;
    [SerializeField] private int startMonth = 7;
    [SerializeField] private int startDay = 1;
    [SerializeField] private int startHour = 8;
    [SerializeField] private int startMinute = 0;

    [Header("Simulation")]
    [SerializeField] private SimulationSpeed currentSpeed = SimulationSpeed.Normal;

    private DateTime currentDateTime;
    private float accumulatedSimulationSeconds;

    public DateTime CurrentDateTime => currentDateTime;
    public SimulationSpeed CurrentSpeed => currentSpeed;
    public bool IsPaused => currentSpeed == SimulationSpeed.Paused;

    public string FormattedDateTime =>
        currentDateTime.ToString("ddd dd MMM yyyy HH:mm:ss");

    public event Action<DateTime> OnSecondChanged;
    public event Action<DateTime> OnMinuteChanged;
    public event Action<DateTime> OnHourChanged;
    public event Action<DateTime> OnDayChanged;

    private void Awake()
    {
        InitialiseClock();
    }

    private void Update()
    {
        if (IsPaused)
        {
            return;
        }

        accumulatedSimulationSeconds +=
            Time.deltaTime * (int)currentSpeed;

        while (accumulatedSimulationSeconds >= 1f)
        {
            accumulatedSimulationSeconds -= 1f;
            AdvanceOneSecond();
        }
    }

    private void InitialiseClock()
    {
        try
        {
            currentDateTime = new DateTime(
                startYear,
                startMonth,
                startDay,
                startHour,
                startMinute,
                0
            );
        }
        catch (ArgumentOutOfRangeException)
        {
            Debug.LogError(
                "WorldClock has an invalid starting date or time. " +
                "The clock has been reset to 1 July 2026 at 08:00."
            );

            currentDateTime = new DateTime(2026, 7, 1, 8, 0, 0);
        }
    }

    private void AdvanceOneSecond()
    {
        DateTime previousDateTime = currentDateTime;
        currentDateTime = currentDateTime.AddSeconds(1);

        OnSecondChanged?.Invoke(currentDateTime);

        if (currentDateTime.Minute != previousDateTime.Minute)
        {
            OnMinuteChanged?.Invoke(currentDateTime);
        }

        if (currentDateTime.Hour != previousDateTime.Hour)
        {
            OnHourChanged?.Invoke(currentDateTime);
        }

        if (currentDateTime.Date != previousDateTime.Date)
        {
            OnDayChanged?.Invoke(currentDateTime);
        }

        Debug.Log(FormattedDateTime);
    }

    public void SetSpeed(SimulationSpeed newSpeed)
    {
        currentSpeed = newSpeed;
    }

    public void Pause()
    {
        SetSpeed(SimulationSpeed.Paused);
    }

    public void Resume()
    {
        SetSpeed(SimulationSpeed.Normal);
    }

    public void TogglePause()
    {
        if (IsPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }
}