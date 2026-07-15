using UnityEngine;

namespace Generation_Procedural
{
    public class LootBehavior : IInteractibleElement
    {
        private ItemObject m_itemContain;

        [SerializeField] private Color[] m_colorRarety;
        [SerializeField] private GameObject[] m_lootVFX;

        [Header("Reference")]
        [SerializeField] private TMPro.TMP_Text m_titleText;


        private Vector2 m_speedObject;
        private float m_durationMovement;
        private float m_timerCounter;
        private Vector3 m_horizontalDiretion = new Vector3();
        private float m_customGravity = 0;


        private const float m_minAngleTrajectory = 0;
        private const float m_maxAngleTrajectory = 90;
        private const float m_maxPower = 10;
        private const float m_lootOffsetHeight = 0.4f;
        private const float m_lootOffsetHeightVfx = 0.5f;

        private bool isInteractible = false;

        #region  Unity Functions

        public void FixedUpdate()
        {
            UpdateMovement();
        }

        #endregion


        public void InitComponent(ItemObject item)
        {
            m_itemContain = item;
            m_titleText.text = item.name;
            m_titleText.color = m_colorRarety[(int)item.rarety];
            GameObject.Instantiate(m_lootVFX[(int)item.rarety], transform.position - Vector3.up * m_lootOffsetHeightVfx, Quaternion.identity, transform);
            isInteractible = true;

            GetComponent<MeshRenderer>().material.color = m_colorRarety[(int)item.rarety];
        }


        public void LaunchMouvementFunction(float power, float duration, Vector3 origin, Vector3 destination)
        {
            float curveAngleRatio = Mathf.Clamp(power / m_maxPower, 0, 1);
            float angle = Mathf.Lerp(m_minAngleTrajectory, m_maxAngleTrajectory, curveAngleRatio);

            float totalSpeed = GetSpeed(Vector3.Distance(origin, destination), duration, angle);
            m_customGravity = GetGravity(totalSpeed, duration, angle);

            Vector2 speed = new Vector2();
            speed.x = totalSpeed * Mathf.Cos(angle * Mathf.Deg2Rad);
            speed.y = totalSpeed * Mathf.Sin(angle * Mathf.Deg2Rad);


            m_speedObject = speed;
            m_durationMovement = duration;

            Vector3 originHorizontalDirection = new Vector3(origin.x, 0, origin.z);
            Vector3 destinationHorizontalDirection = new Vector3(destination.x, 0, destination.z);

            m_horizontalDiretion = destinationHorizontalDirection - originHorizontalDirection;


        }

        public void UpdateMovement()
        {
            if (m_timerCounter < m_durationMovement)
            {
                float deltaYMovement = (m_speedObject.y + (m_customGravity * -m_timerCounter)) * Time.deltaTime;
                transform.position += new Vector3(0, deltaYMovement, 0) + m_horizontalDiretion.normalized * m_speedObject.x * Time.deltaTime;
                m_timerCounter += Time.deltaTime;
            }

        }


        public float GetSpeed(float distance, float timeMax, float angle)
        {
            float radianAngle = Mathf.Deg2Rad * angle;
            float speedZero = distance / (timeMax * Mathf.Cos(radianAngle));
            return speedZero;
        }

        float GetGravity(float speed, float timeMax, float angle)
        {
            float radianAngle = Mathf.Deg2Rad * angle;
            float gravitySpeed = 2 * (speed * Mathf.Sin(radianAngle) * timeMax + (transform.position.y - m_lootOffsetHeight));
            gravitySpeed = gravitySpeed / (timeMax * timeMax);

            return gravitySpeed;
        }



        #region Interaction Functions
        public override void Interact()
        {
            GameObject playerGO = GameWorld.GetPlayer();
           
            PlayerController playerController = playerGO.GetComponent<PlayerController>();
            playerController.itemList.Add(m_itemContain);
            playerController.UnSelectedItem();
            isInteractible = false;
            
            Destroy(this.gameObject);
        }



        public override void IsSelected()
        {
            GameWorld.GetUIManager().ShowItemPreview(m_itemContain);
        }

        public override void Deselect()
        {
            GameWorld.GetUIManager().HideItemPreview();
        }

        public override bool IsInteractible()
        {
            return isInteractible;
        }
        #endregion
    }
}
