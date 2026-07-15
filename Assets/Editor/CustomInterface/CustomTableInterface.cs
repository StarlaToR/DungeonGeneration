using UnityEngine;
using UnityEditor;
using System;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;

namespace Generation_Procedural
{


    [CustomEditor(typeof(TableObject))]
    public class CustomTableInterface : Editor
    {
        private IEnumerable<Type> types;
        [SerializeField] private int indexCondition;
        bool isIntTable;
        public override void OnInspectorGUI()
        {


            serializedObject.Update();


            TableObject tableObject = (TableObject)target;
            AssemblyName assemblyName = new AssemblyName("Assembly-CSharp");

            types = Assembly.Load(assemblyName).GetTypes()
                        .Where(x => x.IsSubclassOf(typeof(System.Enum))
                        && x.GetCustomAttribute<ItemEnum>() != null);

            string[] typesNames = new string[types.Count()];
            for (int i = 0; i < types.Count(); i++)
            {
                typesNames[i] = types.ElementAt(i).ToString();
            }

            isIntTable = EditorGUILayout.Toggle("Is Int Table", isIntTable);
            if (!isIntTable)
            {
                SerializedProperty indexEnumTypeProperty = serializedObject.FindProperty("indexTypeEnum");
                
                int indexTemp = EditorGUILayout.Popup("Label", indexEnumTypeProperty.intValue, typesNames);

              
                if (indexTemp != indexEnumTypeProperty.intValue   )
                {
                    indexEnumTypeProperty.intValue = indexTemp;
                    
                    Type type = types.ElementAt(indexEnumTypeProperty.intValue);

                    Array arrayEnumType = Enum.GetValues(type);

                    tableObject.enumType = type;

                    string firstTermEnum = Convert.ChangeType(arrayEnumType.GetValue(0), type).ToString();

                    SerializedProperty hasNoneValueProperty = serializedObject.FindProperty("hasNoneValue");
                    hasNoneValueProperty.boolValue = firstTermEnum == "NONE";
                    serializedObject.ApplyModifiedProperties(); 
                    if (hasNoneValueProperty.boolValue)
                    {
                        Array prevArray = arrayEnumType;
                        arrayEnumType = new System.Enum[prevArray.Length - 1];
                        System.Array.Copy(prevArray, 1, arrayEnumType, 0, arrayEnumType.Length);
                    }
                    
                    tableObject.m_tableStatList = new TableStats[arrayEnumType.Length];
                    for (int i = 0; i < arrayEnumType.Length; i++)
                    {
                        tableObject.m_tableStatList[i].name = Convert.ChangeType(arrayEnumType.GetValue(i), type).ToString();
                    }
                    
                }
            }

            base.OnInspectorGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}
