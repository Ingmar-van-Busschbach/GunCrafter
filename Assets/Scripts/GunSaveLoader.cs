using UnityEngine;
using UnityEngine.UI;

public class GunSaveLoader : MonoBehaviour
{
    [SerializeField] private GunStats gunStats;

    [SerializeField] private RawImage barrel;
    [SerializeField] private RawImage receiver;
    [SerializeField] private RawImage scope;
    [SerializeField] private RawImage stock;
    void Start()
    {
        barrel.texture = gunStats.barrelTexture;
        receiver.texture = gunStats.receiverTexture;
        scope.texture = gunStats.scopeTexture;
        stock.texture = gunStats.stockTexture;
    }

}
