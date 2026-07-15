using UnityEngine;

namespace Generation_Procedural
{
    [CreateAssetMenu(fileName = "Data_DungeonBiome", menuName = "Scriptable Objects/DungeonBiomeData")]
    public class DungeonBiomeData : ScriptableObject
    {
        [SerializeField] private int m_nbCells;
        public int nbCells => m_nbCells;

        [SerializeField] private Vector2 m_spawnZoneRadius;
        public Vector2 spawnZoneRadius => m_spawnZoneRadius;

        [SerializeField] private Vector2 m_roomMaxMinWidth;
        public Vector2 roomMaxMinWidth => m_roomMaxMinWidth;

        [SerializeField] private Vector2 m_roomMaxMinHeight;
        public Vector2 roomMaxMinHeight => m_roomMaxMinHeight;

        [SerializeField] private float m_minHeightWidthRatio;
        public float minHeightWidthRatio => m_minHeightWidthRatio;

        [SerializeField] private Vector2 m_roomThreshold;
        public Vector2 roomThreshold => m_roomThreshold;

        [SerializeField] private float m_reincorporatedEdgePercent;
        public float reincorporatedEdgePercent => m_reincorporatedEdgePercent;
    }
}
