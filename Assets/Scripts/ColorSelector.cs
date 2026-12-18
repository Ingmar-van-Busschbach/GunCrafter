using System;
using UnityEngine;

public class ColorSelector : MonoBehaviour
{
    public int colorIndex;
    public event Action<int> colorChanged;

    public void ColorUp()
    {
        colorIndex++;
        if(colorIndex >= 4)
        {
            colorIndex = 0;
        }
        colorChanged?.Invoke(colorIndex);
    }

    public void ColorDown()
    {
        colorIndex--;
        if (colorIndex < 0)
        {
            colorIndex = 3;
        }
        colorChanged?.Invoke(colorIndex);
    }
}
