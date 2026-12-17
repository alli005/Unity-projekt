using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class ItemHandler : MonoBehaviour
{
    public GameObject ItemModel;
    private bool isInBackpack = false;
    private CrosshairHandler crosshair;
    protected Transform player;
    protected Interact interact;
void Awake()
{
    player = GameObject.Find("Player").transform;
    interact = player.GetComponent<Interact>();
    GameObject crosshairObject = GameObject.Find("ObjectName");

    if (crosshairObject != null)
    {
        crosshair = crosshairObject.GetComponent<CrosshairHandler>();
    }

    if (crosshair == null)
    {
        Debug.LogError(name + ": Could not find CrosshairHandler!", this);
    }
}
 
    public bool IsInBackpack
    {
        get{return isInBackpack;}
        set{isInBackpack = value;}
    }

protected void ItemDescription(string text)
{
    crosshair.DisplayDescription(text);
    crosshair.DisplayTitle(ItemModel.transform.parent.name);
}

}
