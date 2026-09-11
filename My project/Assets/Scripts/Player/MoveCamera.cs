using UnityEngine;

public class PlayerCameraScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject PlayerCam;
    public Transform CamPos;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerCam.transform.position = CamPos.position;
    }
}
