using UnityEngine;

[System.Serializable]
public struct ProjectileConfig
{
    public bool penetrateObjects;
    public float explosionRadius;
    public int explosionDamage;
    public float speed;
    public float maxTravelDistance;

    public float Lifetime => maxTravelDistance / speed;
}