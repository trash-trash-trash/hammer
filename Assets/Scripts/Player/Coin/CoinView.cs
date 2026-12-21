using UnityEngine;

public class CoinView : MonoBehaviour
{
    public CoinBrain coinBrain;
    public MeshRenderer meshRenderer;
    public Material goldMaterial;
    public Material silverMaterial;

    void Awake()
    {
        coinBrain.AnnounceCoinType += SetCoinTypeMaterial;
        coinBrain.AnnounceCollected += TurnMeshRendererOff;
        coinBrain.AnnounceDropped += TurnMeshRendererOn;
    }

    private void TurnMeshRendererOn()
    {
        meshRenderer.enabled = true;
    }

    private void TurnMeshRendererOff(CoinBrain brain)
    {
        meshRenderer.enabled = false;
    }

    public void SetCoinTypeMaterial(CoinType coinType)
    {
        if (coinBrain.coinType == CoinType.Gold)
            meshRenderer.material = goldMaterial;
        else
            meshRenderer.material = silverMaterial;
    }

    void OnDestroy()
    {
        coinBrain.AnnounceCoinType -= SetCoinTypeMaterial;
        coinBrain.AnnounceCollected -= TurnMeshRendererOff;
        coinBrain.AnnounceDropped -= TurnMeshRendererOn;
    }
}