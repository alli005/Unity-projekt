using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public bool open = false;
    public bool locked = false;
    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void DoorInteract()
    {
        if (!locked)
        {
            if (!open)
            {
                animator.SetBool("isOpen", true);
                open = true;
            }
            else
            {
                animator.SetBool("isOpen", false);
                open = false;
            }
        }
        else if(locked)
        {
            print("Playing animation");
            animator.Play("DoorAnimationLocked");
        }
    }
    public void DoorUnlock()
    {
        locked = false;
    }

}
