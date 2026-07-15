using UnityEngine;

namespace Generation_Procedural
{
    public class GameWorld : MonoBehaviour
    {
        private static GameWorld m_instance;
        private ItemGenerator m_itemGenerator;
        private UI_Manager m_uiManager;

        [Header("References")]
        [SerializeField] private GameObject m_playerGo;


        #region Unity Functions
        public void Awake()
        {
            if (m_instance == null)
                m_instance = this;
        }

        public void Start()
        {
            InitComponent();

            RandomGenerator.SetSeed(15);
        }


        #endregion

        private void InitComponent()
        {
            m_itemGenerator = GetComponent<ItemGenerator>();
            m_uiManager = GetComponent<UI_Manager>();
        }

        #region Static Functions

        public static ItemObject GenerateItem(System.Enum[] conditionalEnums = null)
        {
            if (m_instance == null) return null;

            return m_instance.m_itemGenerator.GenerateItem(conditionalEnums);
        }

        public static UI_Manager GetUIManager()
        {
            return m_instance.m_uiManager;
        }

        public static GameObject GetPlayer()
        {
            return m_instance.m_playerGo;
        }


        #endregion
    }
}
