using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    TextMeshProUGUI UIClock;

    public Hour start;
    public Hour end;

    public Hour current;

    public int timeMovement;
    
    float shiftHourDuration => end.hour * 60 + end.minutes - (start.hour * 60 + start.minutes);
    public float currentTimer => GameManager.instance.dayTimer;

    float realShiftDuration;
    float speedRatio;


    [Serializable]
    public struct Hour
    {
        public int hour;
        public int minutes;
    }

    void Start()
    {
        UIClock = GetComponent<TextMeshProUGUI>();
        current = start;
        realShiftDuration = GameManager.instance.dayDuration;
        speedRatio = shiftHourDuration / realShiftDuration;
    }


    void Update()
    {
        //if (currentTimer <= realShiftDuration) {
            int totalMinutes = start.hour * 60 + start.minutes + Mathf.FloorToInt(currentTimer * speedRatio);

            current.hour = totalMinutes / 60;
            current.minutes = totalMinutes % 60;

            if (timeMovement != 1 && current.minutes % timeMovement == 0)
                UIClock.text = $"{current.hour:00}:{current.minutes:00}";
        //}
    }
}
