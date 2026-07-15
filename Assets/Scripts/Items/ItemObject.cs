using UnityEngine;

namespace Generation_Procedural
{
    public class StatsData
    {
        public GameStats type;
        public float statsValue;
        
    }

    public class ItemObject
    {   
        public string name;
        public ItemRarety rarety;
        public ItemType type;
        public WeaponType weaponType;
        public ArmorType armorType;
        public int statsNumber;
        public StatsData[] statsDatas = new StatsData[5] ;

      
    }

  
}
