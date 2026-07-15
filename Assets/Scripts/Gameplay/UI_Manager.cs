using UnityEngine;

namespace Generation_Procedural
{
    public class UI_Manager : MonoBehaviour
    {
        [Header("Objects References")]
        [SerializeField] private ItemInterfaceUI m_itemInterfaceUI;

        public void ShowItemPreview(ItemObject itemObject)
        {
            m_itemInterfaceUI.gameObject.SetActive(true);
            m_itemInterfaceUI.ShowItem(itemObject);
        }

        public void HideItemPreview()
        {
            m_itemInterfaceUI.gameObject.SetActive(false);
        }
    }
}
