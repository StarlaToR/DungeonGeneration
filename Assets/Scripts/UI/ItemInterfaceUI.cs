using TMPro;
using UnityEngine;

namespace Generation_Procedural
{
    public class ItemInterfaceUI : MonoBehaviour
    {
        [Header("References UI ")]
        public TMP_Text itemNameText;
        public TMP_Text itemTypeText;
        public TMP_Text itemRaretyText;
        public TMP_Text itemTypeTwoText;
        public TMP_Text itemStatNumberText;
        public TMP_Text[] itemStatsText;

        public void ShowItem(ItemObject  item)
        {
            itemNameText.text = item.name;
            itemTypeText.text = item.type.ToString() + " , " + item.rarety.ToString();
            itemRaretyText.text ="";
            itemTypeTwoText.text = "";
            if(item.type == ItemType.ARMOR)
            {
                itemTypeText.text += " , " + item.armorType.ToString();
            }
            else
            {
                itemTypeText.text += " , " + item.weaponType.ToString();
            }

            for (int i = 0; i < itemStatsText.Length; i++)
            {
                itemStatsText[i].gameObject.SetActive(false);
            }

            for (int i = 0; i < item.statsNumber; i++)
            {
                itemStatsText[i].gameObject.SetActive(true);
                itemStatsText[i].text = "+" + item.statsDatas[i].statsValue.ToString();
                itemStatsText[i].text += " To " +  item.statsDatas[i].type.ToString().ToLower();
            }

        }

      

       
    }
}
