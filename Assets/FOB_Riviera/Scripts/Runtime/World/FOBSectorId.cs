using System;
using UnityEngine;

namespace FOBRiviera.World
{
    /// <summary>Integer coordinate of a world sector. X grows east; Z grows north.</summary>
    [Serializable]
    public struct FOBSectorId : IEquatable<FOBSectorId>
    {
        public int x;
        public int z;

        public FOBSectorId(int x, int z)
        {
            this.x = x;
            this.z = z;
        }

        public bool Equals(FOBSectorId other) => x == other.x && z == other.z;
        public override bool Equals(object obj) => obj is FOBSectorId other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(x, z);
        public override string ToString() => $"Sector ({x}, {z})";

        public static bool operator ==(FOBSectorId a, FOBSectorId b) => a.Equals(b);
        public static bool operator !=(FOBSectorId a, FOBSectorId b) => !a.Equals(b);

        public Vector3 GetWorldOrigin(float sectorSizeX, float sectorSizeZ)
        {
            return new Vector3(x * sectorSizeX, 0f, z * sectorSizeZ);
        }
    }
}