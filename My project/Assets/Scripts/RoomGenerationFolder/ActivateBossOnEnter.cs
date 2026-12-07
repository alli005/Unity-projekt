using UnityEngine;

public class ActivateBossOnEnter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject oskisObject;
    void OnTriggerEnter(Collider other)
    {
        oskisObject.GetComponent<EnemyController>().enabled = true;
    }
}
