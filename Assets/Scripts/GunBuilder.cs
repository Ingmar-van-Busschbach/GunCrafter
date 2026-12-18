using UnityEngine;
using UnityEngine.UI;

public class GunBuilder : MonoBehaviour
{
    [SerializeField] private RawImage gunImage;
    [SerializeField] private ColorSelector colorSelector;
    [SerializeField] private GunPart gunPart;

    private int partIndex;
    private int colorIndex;

    public float damageMultiplier;
    public float attackDelayMultiplier;
    public float explosionRadiusMultiplier;
    public float movementSpeedMultiplier;
    public float velocityMultiplier;
    public float accuracyMultiplier;
    public float multishotMultiplier;
    public Texture texture;

    private void OnEnable()
    {
        ChangePart();
        colorSelector.colorChanged += ChangeColor;
    }

    private void OnDisable()
    {
        colorSelector.colorChanged -= ChangeColor;
    }

    public void ChangeBarrelUp()
    {
        partIndex++;
        if(partIndex >= gunPart.gunItems.Count)
        {
            partIndex = 0;
        }
        ChangePart();
    }

    public void ChangeBarrelDown()
    {
        partIndex--;
        if (partIndex < 0)
        {
            partIndex = gunPart.gunItems.Count - 1;
        }
        ChangePart();
    }

    private void ChangePart()
    {
        texture = gunPart.Select(partIndex, colorIndex);
        gunImage.texture = texture;
        damageMultiplier = gunPart.gunItems[partIndex].damageMultiplier;
        multishotMultiplier = gunPart.gunItems[partIndex].multishotMultiplier;
        attackDelayMultiplier = gunPart.gunItems[partIndex].attackDelayMultiplier;
        explosionRadiusMultiplier = gunPart.gunItems[partIndex].explosionRadiusMultiplier;
        movementSpeedMultiplier = gunPart.gunItems[partIndex].movementSpeedMultiplier;
        velocityMultiplier = gunPart.gunItems[partIndex].velocityMultiplier;
        accuracyMultiplier = gunPart.gunItems[partIndex].accuracyMultiplier;
    }

    private void ChangeColor(int colorIndex)
    {
        this.colorIndex = colorIndex;
        gunImage.texture = gunPart.Select(partIndex, colorIndex);
    }
}