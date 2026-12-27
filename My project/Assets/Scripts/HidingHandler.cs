using UnityEngine;

public class HidingHandler : MonoBehaviour
{
    [SerializeField] private GameObject hidingPos;
    [SerializeField] private GameObject unHidingPos;

    public void Hide(GameObject player)
    {
        player.GetComponent<PlayerMovement>().enabled = false;
        player.transform.localPosition = hidingPos.transform.position;
        player.GetComponent<Interact>().isHiding = true;
    }
    public void UnHide(GameObject player)
    {
       player.GetComponent<PlayerMovement>().enabled = true;
        player.transform.localPosition = unHidingPos.transform.position;
        player.GetComponent<Interact>().isHiding = false; 
    }
}
