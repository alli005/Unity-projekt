using Unity.VisualScripting;
using UnityEngine;

public class DrawerHandler : MonoBehaviour
{
    private bool open = false;
    private bool hasOpended = false;
    public string forcedItem = null;
    public GameObject spawnableItems;
    private GameObject spawnPos;
    Animator animator;
    Transform spawnedItem;
    void Start()
    {
        animator = transform.GetComponent<Animator>();
        spawnPos = transform.GetChild(0).transform.GetChild(0).gameObject;
    }
    private void SpawnItem()
    {
        spawnableItems.transform.GetChild(Random.Range(0, spawnableItems.transform.childCount));
        spawnedItem = GameObject.Instantiate(spawnableItems.transform.GetChild(Random.Range(0, spawnableItems.transform.childCount)));
        spawnedItem.transform.parent = spawnPos.transform;
        spawnedItem.transform.localPosition = Vector3.zero;
    }
    public void Drawer()
    {
        if (!open)
        {
            animator.Play("DrawerOpen", 0, 0f);
            if (!hasOpended)
            {
                if(Random.Range(0, 10) == 1)
                {
                    SpawnItem();
                }
            }
            hasOpended = true;
            open = true;
        }
        else if (open)
        {
            animator.Play("DrawerClose", 0, 0f);
            open = false;
        }
    }
}
