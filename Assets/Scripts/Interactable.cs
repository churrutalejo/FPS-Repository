using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string promptMessage;
    


    public void Interact()
    {
        interact();
    }

    protected virtual void interact()
    {
        
    }
}
