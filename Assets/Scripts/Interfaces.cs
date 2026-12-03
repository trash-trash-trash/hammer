using UnityEngine;

public interface IHear
{
    public void HeardNoise(Vector3 soundPosition);
}

public interface IGetHammered
{
    public bool CanGetHammered();
}