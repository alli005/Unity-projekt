using System.Collections;
using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public bool open = false;
    public bool locked = false;
    public GameObject lockModel;
    private Animator animator;
    private Interact interactScript;
    private GameObject keyDelete;
    void Start()
    {
        animator = GetComponent<Animator>();
        interactScript = GameObject.Find("Player").transform.GetComponent<Interact>();
    }

    public void DoorInteract(bool hasKey)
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
            if(hasKey == true)
            {
                lockModel.transform.GetComponent<Animator>().Play("LockAnimation");
                locked = false;
                StartCoroutine(DeleteLock());
                keyDelete = interactScript.itemInBackpack;
                interactScript.Drop(interactScript.itemInBackpack.transform);
                Destroy(keyDelete);
            }
            else
            {
                print("Playing animation");
                animator.Play("DoorAnimationLocked");   
                lockModel.transform.GetComponent<Animator>().Play("LockAnimationIdle");
            }
        }
    }
    IEnumerator DeleteLock()
    {
        yield return new WaitForSeconds(2f);
        Destroy(lockModel.transform.parent.gameObject);
    }
}
