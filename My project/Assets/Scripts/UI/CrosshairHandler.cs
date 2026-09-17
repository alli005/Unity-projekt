using TMPro;
using UnityEngine;

public class CrosshairHandler : MonoBehaviour
{
    
    private TMP_Text chText;
    public GameObject playerCam;
    public float maxDistance;
    private Transform groundeditems;

    void Start()
    {
        groundeditems = GameObject.Find("GroundedItems").transform;
        chText = GetComponent<TMP_Text>();
    }
    void Update()
    {
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if (hit.transform.IsChildOf(groundeditems) && hit.transform.tag == "Item")
            {
                chText.enabled = true;
                chText.text = hit.transform.name;
            }
            else
            {
                chText.enabled = false;
            }
        }
    }
}
