using System;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private TMP_Text recordText;
    [SerializeField] private RecordHolder recordHolder;

    bool timeFrozen = false;
    float time = 0;
    string displayText;

    private void Start()
    {
        recordText.text = recordHolder.displayText;
    }

    private void Update()
    {
        if (timeFrozen)
        {
            return;
        }
        time += Time.deltaTime;
        int minutes = TimeSpan.FromSeconds(time).Minutes;
        int seconds = TimeSpan.FromSeconds(time).Seconds;
        float remainder = time % 1;
        remainder *= 100.0f;
        remainder = Mathf.Round(remainder);
        string minutesString = minutes.ToString();
        string secondsString = seconds.ToString();
        string remainderString = remainder.ToString();
        if(minutes < 10)
        {
            minutesString = "0" + minutesString;
        }
        if (seconds < 10)
        {
            secondsString = "0" + secondsString;
        }
        if (remainder < 10)
        {
            remainderString = "0" + remainderString;
        }
        displayText = minutesString + ":" + secondsString + ":" + remainderString;
        text.text = displayText;
        if(time > recordHolder.time)
        {
            recordText.color = Color.red;
        }
    }

    public void FreezeTime()
    {
        timeFrozen = true;
        if(time < recordHolder.time)
        {
            Debug.Log("New Record!");
            recordHolder.time = time;
            recordHolder.displayText = displayText;
            recordText.text = displayText;
        }
    }
}
