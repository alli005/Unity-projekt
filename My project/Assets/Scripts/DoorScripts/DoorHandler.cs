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
    [SerializeField] private GameObject soundOpen;
    [SerializeField] private GameObject soundLocked;
    [SerializeField] private GameObject soundUnLocked;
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
                soundOpen.GetComponent<AudioSource>().Play();
            }
            else
            {
                animator.SetBool("isOpen", false);
                open = false;
                soundOpen.GetComponent<AudioSource>().Play();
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
                soundUnLocked.GetComponent<AudioSource>().Play();
            }
            else
            {
                print("Playing animation");
                animator.Play("DoorAnimationLocked");   
                lockModel.transform.GetComponent<Animator>().Play("LockAnimationIdle");
                soundLocked.GetComponent<AudioSource>().Play();
            }
        }
    }
    IEnumerator DeleteLock()
    {
        yield return new WaitForSeconds(2f);
        Destroy(lockModel.transform.parent.gameObject);
    }
}
