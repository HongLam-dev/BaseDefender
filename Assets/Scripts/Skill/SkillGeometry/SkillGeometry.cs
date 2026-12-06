using System;
using UnityEngine;

public enum GeometryShape
{
    Line,
    Cone,
    Circle,
    Target
}

public abstract class SkillGeometryData
{
    public abstract GeometryShape Shape { get; }
    public abstract bool Contains(
      Vector3 origin,
      Vector3 direction,
      Vector3 targetPosition
  );

    public abstract float GetBoundingRadius();

}