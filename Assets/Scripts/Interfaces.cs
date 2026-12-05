using UnityEngine;

public interface IHear
{
    public void HeardNoise(GameObject sourceObject, Vector3 soundPosition);
}

public interface IGetHammered
{
    public bool CanGetHammered();
}