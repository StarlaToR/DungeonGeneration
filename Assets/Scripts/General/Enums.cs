using UnityEngine;

namespace Generation_Procedural
{
    [ItemEnum]
    public enum Biome
    {
        NONE = 0,
        ICE = 1,
        CAVE =2,
        LAVA = 3,
    }

    public enum RandomFunction
    {
        NONE = 0,
        RAND = 1,
        PARKMILLER =2,
    }
    
    public enum CorridorType
    {
        NONE =0,
        STRAIGHTLINE = 1,
        LSHAPE = 2,
    }



    [ItemEnum]
    public enum Class
    {
        WARRIOR = 0,
        RANGER = 1,
        WIZARD =2,
    }

    [ItemEnum]
    public enum ChestSize
    {
        SMALL= 0,
        MEDIUM =1,
        LARGE =2,
        
    }

    [System.Serializable]
    [ItemEnum]
    public enum GameStats 
    {
        NONE = 0,
        LIFE =1,
        DAMAGE = 2,
        DAMAGE_FIRE = 3, 
        DAMAGE_ICE = 4,
        DAMAGE_ELECTRICITY = 5,
        SPEED =6,
        ARMOR = 7,
    }

    [ItemEnum]
    public enum ItemRarety
    {
        NORMAL =0 ,
        MAGIC = 1,
        RARE =2,
        LEGENDARY = 3,
    }

    [ItemEnum]
    public enum ItemType
    {
        WEAPON = 0,
        ARMOR =1,
    }
    [ItemEnum]
    public enum WeaponType
    {
        NONE = 0,
        SWORD = 1,
        AXE =2,
        BOW =3,
        STAFF =4,
        GUN = 5,
    }
    [ItemEnum]
    public enum ArmorType
    {
        NONE = 0,
        HELMET =1,
        SHOES =2,
        GLOVE =3,
        TORSO = 4,
        BELT = 5,
    }


    public enum DungeonGenerationStage
    {
        CELL_CREATION,
        CELL_SEPARATION,
        CELL_TO_GRID,
        ROOM_SELECTION,
        DELAUNAY_CREATION,
        MST_CREATION,
        PATH_CREATION,
        CELL_CLEANING,
        WALL,
        CHEST,
        MAX,
    }

}
