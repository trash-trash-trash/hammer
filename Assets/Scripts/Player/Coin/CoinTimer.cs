using System.Collections;
using UnityEngine;

public class CoinTimer : MonoBehaviour
{
    public float timeTilAllowedToBeCollected = 2f;

    public bool canCollect = false;

    public void FlipCanCollect(bool input)
    {
        canCollect = input;
    }

    public void StartTimer()
    {
        StartCoroutine(Countdown());
    }

    public IEnumerator Countdown()
    {
        yield return new WaitForSeconds(timeTilAllowedToBeCollected);
        
        FlipCanCollect(true);
    }
}
