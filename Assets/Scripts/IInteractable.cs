using UnityEngine;

public abstract class IInteractable : MonoBehaviour
{
    public bool isActivated;
    public abstract void Activate();
    public abstract void Deactivate();
}
