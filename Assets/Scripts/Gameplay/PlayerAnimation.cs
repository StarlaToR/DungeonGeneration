using UnityEngine;

namespace Generation_Procedural
{
    public class PlayerAnimation : MonoBehaviour
    {
        [SerializeField] private Animator m_playerAnimator;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            m_playerAnimator = GetComponent<Animator>();
        }

        public void OnMove()
        {
            m_playerAnimator.SetBool("Moving", true);
        }

        public void OnIdle()
        {
            m_playerAnimator.SetBool("Moving", false);
        }   
    }
}
