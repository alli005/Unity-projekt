using UnityEngine;

public class ButtonHandler : MonoBehaviour
{
    protected Animator animator;
    public virtual void ButtonPressed()
    {
        animator.Play("ButtonAnimation");
    }

}
