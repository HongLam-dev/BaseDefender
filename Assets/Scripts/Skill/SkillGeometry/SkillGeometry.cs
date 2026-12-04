using System;
using UnityEngine;

public enum GeometryShape
{
    Line,
    Cone,
    Circle,
    Target
}

public enum Origin
{
    Caster,
    CastPosition
}

[CreateAssetMenu(fileName = "NewSkillGeometryData",
    menuName = "Game/Skill Geometry Data"
)]

public abstract class SkillGeometryData : ScriptableObject
{
    public abstract GeometryShape Shape { get; }
    public abstract bool Contains(
      Vector3 origin,
      Vector3 direction,
      Vector3 targetPosition
  );

    public abstract float GetBoundingRadius();
}