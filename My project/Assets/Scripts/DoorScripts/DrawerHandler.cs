using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DrawerHandler : MonoBehaviour
{
    private bool open = false;
    private bool hasOpended = false;
    public GameObject forcedItem = null;
    public GameObject spawnableItems;
    private GameObject spawnPos;
    Animator animator;
    Transform spawnedItem;
    Transform item;
    void Start()
    {
        animator = transform.GetComponent<Animator>();
        spawnPos = transform.GetChild(0).transform.GetChild(0).gameObject;
        spawnableItems = GameObject.Find("Items");
    }
    private void SpawnItem()
    {
        if(forcedItem != null)
        {
            item = forcedItem.transform;
            spawnedItem = Instantiate(item);
            spawnedItem.transform.name = forcedItem.transform.name;
        }
        else
        {
            item = spawnableItems.transform.GetChild(Random.Range(0, spawnableItems.transform.childCount));
            spawnedItem = Instantiate(item);
        }

        

  
        Vector3 originalScale = spawnedItem.lossyScale;

        spawnedItem.SetParent(spawnPos.transform, false);


        Vector3 parentScale = spawnPos.transform.lossyScale;

        spawnedItem.localScale = new Vector3(
            originalScale.x / parentScale.x,
            originalScale.y / parentScale.y,
            originalScale.z / parentScale.z
        );

        spawnedItem.localPosition = Vector3.zero;
        spawnedItem.localRotation = Quaternion.identity;
    }
    private IEnumerator SpawnWait()
    {
        yield return new WaitForSeconds(0.65f);
        SpawnItem();
    }
    public void Drawer()
    {
        if (!open)
        {
            animator.Play("DrawerOpen", 0, 0f);
            if (!hasOpended)
            {
                if(forcedItem != null)
                {
                    StartCoroutine(SpawnWait());
                }
                else if(Random.Range(0, 4) == 1)
                {
                    StartCoroutine(SpawnWait());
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
