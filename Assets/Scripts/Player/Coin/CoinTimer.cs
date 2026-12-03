using System.Collections;
using UnityEngine;

public class CoinTimer : MonoBehaviour
{
    public float timeTilAllowedToBeCollected = 2f;

    public bool canCollect = false;

    public void OnEnable()
    {
        canCollect = false;
        StartCoroutine(Countdown());
    }

    public IEnumerator Countdown()
    {
        yield return new WaitForSeconds(timeTilAllowedToBeCollected);
        
        canCollect = true;
    }
}
