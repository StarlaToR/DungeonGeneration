using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Generation_Procedural
{
    public class PlayerController : MonoBehaviour
    {
        [Header("Player Info")]
        [SerializeField] private Class m_playerClass;

        [Header("Mouvement Variables")]
        [SerializeField] private float m_speed = 5;

        [Header("Rotation Variables")]
        [SerializeField] private LayerMask m_decorMask;

        [Header("Interact Variables")]
        [SerializeField] private LayerMask m_interactibleMask;
        [SerializeField] private float m_radiusDetection;
        private const float m_validDotAngleDetection = 0.45f;
        private GameObject m_itemSelected;
        [SerializeField] private bool m_canInteract = true;
        [SerializeField] private GameObject m_uiInteractGO = null;


        private Vector3 m_moveInputValue;
        private Vector2 m_mousePosition;

        private Rigidbody m_rigidbody;

        
        [HideInInspector] public List<ItemObject> itemList = new List<ItemObject>();

        private PlayerAnimation m_playerAnimation;


        #region Unity Functions

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            m_rigidbody = GetComponent<Rigidbody>();
            m_playerAnimation = GetComponentInChildren<PlayerAnimation>();
        }


        public void FixedUpdate()
        {
            UpdateMovement();
        }

        // Update is called once per frame
        void Update()
        {
            UpdateRotation();
            SearchInteractibleElement();
        }
        #endregion;

        #region Inputs Functions 
        public void MoveInput(InputAction.CallbackContext ctx)
        {
            m_moveInputValue = Vector3.zero;

            if (!ctx.performed) return;
            Vector2 rawMoveInput = ctx.ReadValue<Vector2>();
            m_moveInputValue.x = rawMoveInput.x;
            m_moveInputValue.z = rawMoveInput.y;

        }

        public void InteractInput(InputAction.CallbackContext ctx)
        {
            if (ctx.started)
            {
                ActiveInteraction();
            }
        }

        public void MousePositionInput(InputAction.CallbackContext ctx)
        {
            m_mousePosition = ctx.ReadValue<Vector2>();
        }
        #endregion

        #region Movement Functions

        private void UpdateRotation()
        {
            Ray ray = Camera.main.ScreenPointToRay(m_mousePosition);
            RaycastHit hit = new RaycastHit();
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, m_decorMask))
            {
                Vector3 direction = hit.point - transform.position;
                direction.y = 0;
                float angle = Vector3.SignedAngle(Vector3.forward, direction.normalized, Vector3.up);
                transform.rotation = Quaternion.Euler(transform.eulerAngles.x, angle, transform.eulerAngles.z);
            }
        }

        private void UpdateMovement()
        {

            if (m_moveInputValue == Vector3.zero)
            {
                m_playerAnimation.OnIdle();
            }
            else
            {
                m_playerAnimation.OnMove();
            }    



            m_rigidbody.linearVelocity = transform.rotation * m_moveInputValue.normalized * m_speed;
        }
        #endregion

        #region Interaction Functions

        private void SearchInteractibleElement()
        {
            if (!m_canInteract) return;

            Collider[] collidersDetected = Physics.OverlapSphere(transform.position, m_radiusDetection, m_interactibleMask);
            if (collidersDetected.Length == 0)
            {
                m_uiInteractGO.SetActive(false);
                return;
            }

            float minDistance = m_radiusDetection;
            Collider validObject = null;
            for (int i = 0; i < collidersDetected.Length; i++)
            {
                Vector3 directionItem = collidersDetected[i].transform.position - transform.position;
                directionItem.y = 0;

                float dotResult = Vector3.Dot(transform.forward, directionItem.normalized);
                if (dotResult < m_validDotAngleDetection) continue;

                float distance = Vector3.Distance(transform.position, collidersDetected[i].transform.position);


                if (distance > minDistance) continue;

                minDistance = distance;
                validObject = collidersDetected[i];
            }

            if (validObject != null && m_itemSelected != validObject.gameObject)
            {

                IInteractibleElement interactableComponent = validObject.GetComponent<IInteractibleElement>();
                if (!interactableComponent.IsInteractible())
                {
                    m_uiInteractGO.SetActive(false);
                    m_itemSelected = null;
                    return;
                }

                if (m_itemSelected != null || !interactableComponent.IsInteractible())
                {
                    IInteractibleElement interactibleElementPrev = m_itemSelected.GetComponent<IInteractibleElement>();
                    interactibleElementPrev.Deselect();
                    
                }
               

                m_itemSelected = validObject.gameObject;
                IInteractibleElement interactibleElement = m_itemSelected.GetComponent<IInteractibleElement>();
                interactibleElement.IsSelected();
               
                m_uiInteractGO.SetActive(true);
            }
            if (validObject == null)
            {
                if (m_itemSelected != null)
                {
                    IInteractibleElement interactibleElementPrev = m_itemSelected.GetComponent<IInteractibleElement>();
                    interactibleElementPrev.Deselect();
                }

                m_uiInteractGO.SetActive(false);
                m_itemSelected = null;
            }

        }

        private void ActiveInteraction()
        {
            if (!m_itemSelected || !m_canInteract) return;

            IInteractibleElement interactibleElement = m_itemSelected.GetComponent<IInteractibleElement>();

            if (!interactibleElement) return;

            interactibleElement.Interact();
        }

        public void UnSelectedItem()
        {
            m_itemSelected.GetComponent<IInteractibleElement>().Deselect();
            m_itemSelected = null;
        }
        #endregion

        public Class GetClass() { return m_playerClass; }
    }
}
