using UnityEngine;

namespace Generation_Procedural
{
    public abstract class IInteractibleElement : MonoBehaviour
    {
        public abstract void Interact();
        public abstract void IsSelected();
        public abstract void Deselect();
        public abstract bool IsInteractible();
    }
}
