using System;
using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    public GameObject buttonModel;
    private Animator animator;
    protected bool isActive = true;
    [SerializeField]

    void Start()
    {
        animator = buttonModel.GetComponent<Animator>();

    }
    public virtual void ButtonPressed()
    {
        if (isActive)
        {
            animator.Play("ButtonAnimation", 0, 0f);
        }
    }


}
