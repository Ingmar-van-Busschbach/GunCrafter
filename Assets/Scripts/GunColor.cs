using UnityEngine;

[CreateAssetMenu(fileName = "GunItem", menuName = "ScriptableObjects/GunItem", order = 1)]
public class GunItem : ScriptableObject
{
    public Texture red;
    public Texture green;

    public Texture purple;
    public Texture sand;

    public float damageMultiplier = 1;
    public float multishotMultiplier = 1;
    public float attackDelayMultiplier = 1;
    public float explosionRadiusMultiplier = 1;
    public float movementSpeedMultiplier = 1;
    public float velocityMultiplier = 1;
    public float accuracyMultiplier = 1;
}
