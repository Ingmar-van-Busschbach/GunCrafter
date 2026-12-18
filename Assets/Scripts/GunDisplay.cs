using UnityEngine;
using UnityEngine.UI;

public class GunDisplay : MonoBehaviour
{
    [SerializeField] private RawImage barrel;
    [SerializeField] private RawImage receiver;
    [SerializeField] private RawImage scope;
    [SerializeField] private RawImage stock;

    [SerializeField] private GunStats gunStats;

    private void Start()
    {
        barrel.texture = gunStats.barrelTexture;
        receiver.texture = gunStats.receiverTexture;
        scope.texture = gunStats.scopeTexture;
        stock.texture = gunStats.stockTexture;
    }
}
