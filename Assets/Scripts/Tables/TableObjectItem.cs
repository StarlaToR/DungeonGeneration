using System;
using UnityEngine;

namespace Generation_Procedural
{
    [CreateAssetMenu(fileName = "TableObjectItem", menuName = "Scriptable Objects/TableObjectItem")]
    public class TableObjectItem : ScriptableObject
    {
        public Type type;

        public virtual object GetObjectItem()
        {
            return null;
        }

        public virtual float[] GetNumberRange()
        {
            return null;
        }
    }
}
