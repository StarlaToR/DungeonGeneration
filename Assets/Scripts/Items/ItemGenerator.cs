using System.Collections.Generic;
using UnityEngine;

namespace Generation_Procedural
{
    /// <summary>
    /// System attribute to reconize enum
    /// </summary>
    public class ItemEnum : System.Attribute { }

    public class ItemGenerator : MonoBehaviour
    {
        [Header("Reference Tables")]
        public TableObject itemRaretyTable;
        public TableObject itemTypeTable;
        public TableObject itemWeaponTable;
        public TableObject itemArmorTable;
        public TableObject itemStatNumberTable;
        public TableObject itemStatTable;

        #region Unity Functions     
        public void Start()
        {
            itemRaretyTable.Clone();
            itemTypeTable.Clone();
            itemWeaponTable.Clone();
            itemArmorTable.Clone();
            itemStatNumberTable.Clone();
            itemStatTable.Clone();
        }
        #endregion

        #region Tables Functions
        public T GetEnumTableValue<T>(TableObject tableObject, System.Enum[] conditionList = null) where T : System.Enum
        {

            if (conditionList != null)
            {
                for (int i = 0; i < conditionList.Length; i++)
                {
                    tableObject.ApplyConditions(conditionList[i]);
                }
            }

            float percent = RandomGenerator.RandomFloat(0, 1);
            int index = tableObject.GetIndexValue(percent);

            tableObject.ResetTableWeight();
            return (T)System.Enum.GetValues(typeof(T)).GetValue(index);
        }

        public int GetIntTableValue(TableObject tableObject, System.Enum[] conditionList = null)
        {
            if (conditionList != null)
            {
                for (int i = 0; i < conditionList.Length; i++)
                {
                    tableObject.ApplyConditions(conditionList[i]);
                }
            }

            float percent = RandomGenerator.RandomFloat(0, 1);
            int result = tableObject.GetIntValue(percent);
            tableObject.ResetTableWeight();

            return result;
        }



        public ItemObject GenerateItem(System.Enum[] conditionalParameters)
        {
            ItemObject itemsObject = new ItemObject();

            List<System.Enum> enumsList = new List<System.Enum>(conditionalParameters);
            itemsObject.rarety = GetEnumTableValue<ItemRarety>(itemRaretyTable, conditionalParameters);
            enumsList.Add(itemsObject.rarety);


            itemsObject.type = GetEnumTableValue<ItemType>(itemTypeTable);

            if (itemsObject.type == ItemType.WEAPON)
            {
                itemsObject.weaponType = GetEnumTableValue<WeaponType>(itemWeaponTable, enumsList.ToArray());
                itemsObject.armorType = ArmorType.NONE;
                itemsObject.name = itemsObject.rarety.ToString() + " " + itemsObject.weaponType.ToString();
            }
            else
            {

                itemsObject.weaponType = WeaponType.NONE;
                itemsObject.armorType = GetEnumTableValue<ArmorType>(itemArmorTable, enumsList.ToArray());
                itemsObject.name = itemsObject.rarety.ToString() + " " + itemsObject.armorType.ToString();
            }


            itemsObject.statsNumber = GetIntTableValue(itemStatNumberTable,enumsList.ToArray());
            itemsObject.statsDatas = new StatsData[itemsObject.statsNumber];
            for (int i = 0; i < itemsObject.statsNumber; i++)
            {

                itemsObject.statsDatas[i] = new StatsData();
                itemsObject.statsDatas[i].type = GetEnumTableValue<GameStats>(itemStatTable, enumsList.ToArray());
                int indexValue = (int)itemsObject.statsDatas[i].type;

                itemStatTable.ExcludeTableOption(indexValue);

                TableObjectItem item = itemStatTable.GetTableItemObject(indexValue);
                float percent = RandomGenerator.RandomFloat(0, 1);
                float[] values = item.GetNumberRange();
                itemsObject.statsDatas[i].statsValue = Mathf.RoundToInt(Mathf.Lerp(values[0], values[1], percent));
            }

            itemStatTable.ResetTableOptions();

            return itemsObject;
        }

        #endregion
    }
}
