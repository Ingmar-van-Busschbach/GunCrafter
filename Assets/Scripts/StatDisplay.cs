using TMPro;
using UnityEngine;

public class StatDisplay : MonoBehaviour
{
    [SerializeField] private GunStats gunStats;

    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text multishotText;
    [SerializeField] private TMP_Text fireDelayText;
    [SerializeField] private TMP_Text explosionRadiusText;
    [SerializeField] private TMP_Text accuracyText;
    [SerializeField] private TMP_Text velocityText;
    [SerializeField] private TMP_Text movementSpeedText;

    private void Start()
    {
        Display();
    }

    public void Display()
    {
        damageText.text = gunStats.damage.ToString();
        multishotText.text = gunStats.multishot.ToString();
        fireDelayText.text = gunStats.attackDelay.ToString();
        explosionRadiusText.text = gunStats.explosionRadius.ToString();
        accuracyText.text = gunStats.accuracy.ToString();
        velocityText.text = gunStats.velocity.ToString();
        movementSpeedText.text = gunStats.movementSpeed.ToString();
    }
}
