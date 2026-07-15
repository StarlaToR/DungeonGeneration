using UnityEngine;

namespace Generation_Procedural
{
    public class CameraBehavior : MonoBehaviour
    {
        [Header("Camera Target")]
        [SerializeField] private GameObject m_target;

        private Vector3 m_cameraOffset;

        #region Unity Functions
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            m_cameraOffset = m_target.transform.position - transform.position;
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = m_target.transform.position - m_cameraOffset;
        }

        #endregion
    }
}
