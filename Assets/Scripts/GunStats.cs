using UnityEngine;

[CreateAssetMenu(fileName = "GunStats", menuName = "ScriptableObjects/GunStats", order = 1)]
public class GunStats : ScriptableObject
{
    public float damage;
    public float multishot;
    public float attackDelay;
    public float explosionRadius;
    public float accuracy;
    public float velocity;
    public float movementSpeed;

    public Texture barrelTexture;
    public Texture scopeTexture;
    public Texture receiverTexture;
    public Texture stockTexture;
}
