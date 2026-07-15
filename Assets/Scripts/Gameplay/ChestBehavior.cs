using System.Collections;
using UnityEngine;

namespace Generation_Procedural
{
    public class ChestBehavior : IInteractibleElement
    {
        [Header("Reference")]
        [SerializeField] private GameObject m_prefabLoot;

        [Header("Chest Parameter")]
        public Biome biome;
        public ChestSize size;
        public int minLoot = 1;
        public int maxLoot = 5;

        [SerializeField] private float m_openTimer = 0.5f;
        [SerializeField] private Animator m_animator;

        private bool m_isAlreadyOpen = false;

        private const float m_angleLootDirection = 30;
        private const float m_powerLootTrajectory = 7;
        private const float m_durationLootTrajectory = 0.35f;
        private const float m_minDistanceLootTrajectory = 1.5f;
        private const float m_maxDistanceLootTrajectory = 3.5f;

        public void Start()
        {
            m_animator = GetComponent<Animator>();
        }


        public override void Interact()
        {
            if (m_isAlreadyOpen) return;


            m_animator.SetBool("IsOpen", true);
            m_isAlreadyOpen = true;
            StartCoroutine(OpenChest());
        }

        public IEnumerator OpenChest()
        {
            yield return new WaitForSeconds(m_openTimer);

            int lootNumber = RandomGenerator.RandomInt(minLoot, maxLoot);
            for (int i = 0; i < lootNumber; i++)
            {
                GameObject instance = GameObject.Instantiate(m_prefabLoot, transform.position  , Quaternion.identity);
                LootBehavior lootBehavior = instance.GetComponent<LootBehavior>();

                PlayerController playerController = GameWorld.GetPlayer().GetComponent<PlayerController>();

                System.Enum[] conditionalEnum = new System.Enum[] { biome,size,playerController.GetClass()};
                ItemObject itemObject = GameWorld.GenerateItem(conditionalEnum);
                lootBehavior.InitComponent(itemObject);

                float angle = RandomGenerator.RandomFloat(-m_angleLootDirection, m_angleLootDirection);
                float distance = RandomGenerator.RandomFloat(m_minDistanceLootTrajectory, m_maxDistanceLootTrajectory);
                Vector3 finalDirLoot = Quaternion.Euler(0,angle,0)* transform.forward;
                lootBehavior.LaunchMouvementFunction(m_powerLootTrajectory, m_durationLootTrajectory, transform.position, transform.position + finalDirLoot * distance);

                yield return new WaitForSeconds(Time.deltaTime);
            }

        }

        public override void IsSelected()
        {
            
        }

        public override void Deselect()
        {
           
        }

        public override bool IsInteractible()
        {
            return !m_isAlreadyOpen;
        }
    }
}
