using UnityEngine;

namespace Generation_Procedural
{
    [CreateAssetMenu(fileName = "TableIntervalNumber", menuName = "Scriptable Objects/TableIntervalNumber")]
    public class TableIntervalNumber : TableObjectItem
    {
        public float minValue = 0;
        public float maxValue = 0;
        public TableIntervalNumber()
        {
            type = typeof(TableIntervalNumber);
        }


        public override float[] GetNumberRange()
        {
            return new float[2] {minValue,maxValue};
        }
    }
}
