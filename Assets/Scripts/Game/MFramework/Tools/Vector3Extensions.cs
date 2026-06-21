using UnityEngine;

namespace Game.MFramework.Tools
{
    public static class Vector3Extensions
    {
        
        public static Vector3 Add(this Vector3 v, float f)
        {
            return new Vector3(v.x + f, v.y + f, v.z + f);
        }
        
        public static Vector3 AddX(this Vector3 v, float f)
        {
            return new Vector3(v.x + f, v.y, v.z);
        }
        
        public static Vector3 AddY(this Vector3 v, float f)
        {
            return new Vector3(v.x, v.y + f, v.z);
        }
        
        public static Vector3 AddZ(this Vector3 v, float f)
        {
            return new Vector3(v.x, v.y, v.z + f);
        }
    }
}