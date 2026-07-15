using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Generation_Procedural
{
    [System.Serializable]
    public struct ConditionalWeight
    {
        public string key;
        public float weight;
    }

    [System.Serializable]
    public struct TableStats
    {
        public string name;
        public float percent { get; private set; }
        public float weight;
        public TableIntervalNumber objectData;
        [HideInInspector] public bool isExclude;

        public List<ConditionalWeight> conditionalWeights;

        public void SetPercent(float percent)
        {
            this.percent = percent;
        }
    }




    [System.Serializable]
    [CreateAssetMenu(fileName = "TableObject", menuName = "Scriptable Objects/TableObject")]
    public class TableObject : ScriptableObject
    {
        private struct OperationTable
        {
            public int indexTableItem;
            public int indexConditionalWeight;
        }

#if UNITY_EDITOR

        [HideInInspector] public int indexTypeEnum;
#endif 


        [HideInInspector] public bool hasNoneValue;

        [SerializeField] public Type enumType;
        [SerializeField] public TableStats[] m_tableStatList;

        private Stack<OperationTable> operationStack = new Stack<OperationTable>();

        public void Clone()
        {
            CalculPercent();
        }

        public void CalculPercent()
        {
            float weightSum = 0;
            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                if (!m_tableStatList[i].isExclude)
                    weightSum += m_tableStatList[i].weight;
            }

            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                if (!m_tableStatList[i].isExclude)
                {
                    float percent = m_tableStatList[i].weight / weightSum;
                    m_tableStatList[i].SetPercent(percent);
                }
                else
                {
                    m_tableStatList[i].SetPercent(0);
                }
            }
        }

        public int GetIndexValue(float rate)
        {
            rate = Mathf.Clamp(rate, 0, 1);

            float percentSum = 0;
            int index = 0;
            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                index = i;
                float totalPercent = percentSum;
                totalPercent +=  m_tableStatList[i].percent;
                if (rate < totalPercent)
                {
                    return index + (hasNoneValue ? 1 : 0);
                }

                percentSum += m_tableStatList[i].percent;
            }

            return index + (hasNoneValue ? 1 : 0);
        }

        public int GetIntValue(float rate)
        {
            rate = Mathf.Clamp(rate, 0, 1);

            float percentSum = 0;
            int index = 0;
            int result = -1;
            bool isSucess = false;
            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                index = i;
                if (rate < percentSum + m_tableStatList[i].percent)
                {
                    result = -1;
                    isSucess = int.TryParse(m_tableStatList[index].name, out result);
                    return result;
                }

                percentSum += m_tableStatList[i].percent;
            }
            isSucess = int.TryParse(m_tableStatList[index].name, out result);

            return result;
        }

        public float GetFloatValue(float rate)
        {
            rate = Mathf.Clamp(rate, 0, 1);

            float percentSum = 0;
            int index = 0;
            float result = -1;
            bool isSucess = false;
            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                index = i;
                if (rate < percentSum + m_tableStatList[i].percent)
                {
                    isSucess = float.TryParse(m_tableStatList[index].name, out result);
                    return result;
                }

                percentSum += m_tableStatList[i].percent;
            }

            isSucess = float.TryParse(m_tableStatList[index].name, out result);

            return result;
        }

        public TableObjectItem GetTableItemObject(int index)
        {
            int offsetIndex = (hasNoneValue ? 1 : 0);
            return m_tableStatList[index - offsetIndex].objectData;
        }

        public void ExcludeTableOption(int index)
        {
            int offsetIndex = (hasNoneValue ? 1 : 0);
            m_tableStatList[index - offsetIndex].isExclude = true;

            CalculPercent();
        }

        public void ResetTableOptions()
        {
            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                m_tableStatList[i].isExclude = false;
            }

            CalculPercent();
        }

        public void ResetTableWeight()
        {
            while (operationStack.Count != 0)
            {
                OperationTable operationTable = operationStack.Pop();

                m_tableStatList[operationTable.indexTableItem].weight -= m_tableStatList[operationTable.indexTableItem].conditionalWeights[operationTable.indexConditionalWeight].weight;
            }
        }

        public void ApplyConditions(System.Enum enumType)
        {
            string enumName = enumType.ToString();

            for (int i = 0; i < m_tableStatList.Length; i++)
            {
                for (int j = 0; j < m_tableStatList[i].conditionalWeights.Count; j++)
                {
                    if (m_tableStatList[i].conditionalWeights[j].key == enumName)
                    {
                        OperationTable operationTable = new OperationTable();
                        operationTable.indexTableItem = i;
                        operationTable.indexConditionalWeight = j;

                        m_tableStatList[i].weight += m_tableStatList[i].conditionalWeights[j].weight;
                        operationStack.Push(operationTable);

                    }
                }
            }

            CalculPercent();


            //for (int i = 0; i < enumConditionModificators.Length; i++)
            //{
            //    EnumConditionModificator enumConditionModificator = enumConditionModificators[i];
            //    if (enumConditionModificator.enumMapper.baseEnum.Equals(enumType.GetType()))
            //    {
            //        int indexEnumMap = -1;
            //        Array baseEnumValueArray = System.Enum.GetValues(enumConditionModificator.enumMapper.baseEnum);
            //        for (int j = 0; j < enumConditionModificator.enumMapper.indexEnumValue.Length; j++)
            //        {

            //            if (enumType.Equals(baseEnumValueArray.GetValue(j)))
            //            {
            //                indexEnumMap = j;
            //                break;
            //            }
            //        }

            //        if (indexEnumMap == -1)
            //            return;

            //        int[][] enumMapValue = enumConditionModificators[i].enumMapper.enumValueMap;

            //        for (int j = 0; j < enumMapValue[indexEnumMap].Length; j++)
            //        {
            //            OperationTable operationTable = new OperationTable();
            //            operationTable.indexTable = enumMapValue[indexEnumMap][j];
            //            operationTable.mathFunction = enumConditionModificator.mathFunction;

            //            operationTable.mathFunction.ExecuteMathFunction(m_tableStatList[operationTable.indexTable].weight);
            //            operationStack.Push(operationTable);
            //        }

            //        break;

            //    }
            //}
        }
    }



}
