using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "GunPart", menuName = "ScriptableObjects/GunPart", order = 1)]
public class GunPart : ScriptableObject
{
    public List<GunItem> gunItems;

    public Texture Select(int x, int y)
    {
        if(x >= gunItems.Count || x < 0)
        {
            return null;
        }
        switch (y)
        {
            case 0:
                return gunItems[x].red;
            case 1:
                return gunItems[x].green;
            case 2:
                return gunItems[x].purple;
            default:
                return gunItems[x].sand;
        }
    }
}
