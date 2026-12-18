using UnityEngine;

public class StatBuilder : MonoBehaviour
{
    [SerializeField] private GunBuilder barrelBuilder;
    [SerializeField] private GunBuilder stockBuilder;
    [SerializeField] private GunBuilder receiverBuilder;
    [SerializeField] private GunBuilder scopeBuilder;

    [SerializeField] private GunStats gunStats;

    private void Start()
    {
        Build();
    }

    public void Build()
    {
        //Receiver
        gunStats.damage = receiverBuilder.damageMultiplier;
        gunStats.multishot = receiverBuilder.multishotMultiplier;
        gunStats.attackDelay = receiverBuilder.attackDelayMultiplier;
        gunStats.explosionRadius = receiverBuilder.explosionRadiusMultiplier;
        gunStats.movementSpeed = receiverBuilder.movementSpeedMultiplier;
        gunStats.velocity = receiverBuilder.velocityMultiplier;
        gunStats.accuracy = receiverBuilder.accuracyMultiplier;
        gunStats.receiverTexture = receiverBuilder.texture;

        //Barrel
        gunStats.damage *= barrelBuilder.damageMultiplier;
        gunStats.multishot *= barrelBuilder.multishotMultiplier;
        gunStats.attackDelay *= barrelBuilder.attackDelayMultiplier;
        gunStats.explosionRadius *= barrelBuilder.explosionRadiusMultiplier;
        gunStats.movementSpeed *= barrelBuilder.movementSpeedMultiplier;
        gunStats.velocity *= barrelBuilder.velocityMultiplier;
        gunStats.accuracy *= barrelBuilder.accuracyMultiplier;
        gunStats.barrelTexture = barrelBuilder.texture;

        //Stock
        gunStats.damage *= stockBuilder.damageMultiplier;
        gunStats.multishot *= stockBuilder.multishotMultiplier;
        gunStats.attackDelay *= stockBuilder.attackDelayMultiplier;
        gunStats.explosionRadius *= stockBuilder.explosionRadiusMultiplier;
        gunStats.movementSpeed *= stockBuilder.movementSpeedMultiplier;
        gunStats.velocity *= stockBuilder.velocityMultiplier;
        gunStats.accuracy *= stockBuilder.accuracyMultiplier;
        gunStats.stockTexture = stockBuilder.texture;

        //Scope
        gunStats.damage *= scopeBuilder.damageMultiplier;
        gunStats.multishot *= scopeBuilder.multishotMultiplier;
        gunStats.attackDelay *= scopeBuilder.attackDelayMultiplier;
        gunStats.explosionRadius *= scopeBuilder.explosionRadiusMultiplier;
        gunStats.movementSpeed *= scopeBuilder.movementSpeedMultiplier;
        gunStats.velocity *= scopeBuilder.velocityMultiplier;
        gunStats.accuracy *= scopeBuilder.accuracyMultiplier;
        gunStats.scopeTexture = scopeBuilder.texture;
    }
}
