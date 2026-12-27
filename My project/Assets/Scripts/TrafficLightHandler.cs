using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TrafficLightHandler : MonoBehaviour
{
    //LightHouse 1
    [SerializeField] private GameObject greenLight1;
    [SerializeField] private GameObject yellowLight1;
    [SerializeField] private GameObject redLight1;

    //lighthouse 2
    [SerializeField] private GameObject greenLight2;
    [SerializeField] private GameObject yellowLight2;
    [SerializeField] private GameObject redLight2;

    [SerializeField] private GameObject car;
    //Trigger
    //[SerializeField] private GameObject triggerColider;
    private string lightState = "";

    void Start()
    {
        AllOff();
        StartCoroutine(LightCycle());
    }

    private IEnumerator LightCycle()
    {
        while (true)
        {
            RedLight();
            yield return new WaitForSeconds(10f);
            YellowLight();
            yield return new WaitForSeconds(3f);
            GreenLight();
            yield return new WaitForSeconds(3f);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        RunOverConditions(other);
    }
    private void OnTriggerStay(Collider other)
    {
        RunOverConditions(other);
    }
    private void OnTriggerExit(Collider other)
    {
       RunOverConditions(other); 
    }
    private void RunOverConditions(Collider other)
    {
        if (other.CompareTag("Player") && lightState == "Red")
        {
            RunOver(other.transform);
        }
    }
    private void RunOver(Transform player)
    {
        car.GetComponent<CarHandler>().enabled = true;
    }
    private void GreenLight()
    {
        lightState = "Green";
        AllOff();
        greenLight1.transform.GetChild(0).transform.gameObject.SetActive(true);
        greenLight2.transform.GetChild(0).transform.gameObject.SetActive(true);
    }
    private void YellowLight()
    {
        lightState = "Yellow";
        yellowLight1.transform.GetChild(0).transform.gameObject.SetActive(true);
        yellowLight2.transform.GetChild(0).transform.gameObject.SetActive(true);
    }
    private void RedLight()
    {
        AllOff();
        lightState = "Red";
        redLight1.transform.GetChild(0).transform.gameObject.SetActive(true);
        redLight2.transform.GetChild(0).transform.gameObject.SetActive(true);
    }
    private void AllOff()
    {
        greenLight1.transform.GetChild(0).transform.gameObject.SetActive(false);
        greenLight2.transform.GetChild(0).transform.gameObject.SetActive(false);
        yellowLight1.transform.GetChild(0).transform.gameObject.SetActive(false);
        yellowLight2.transform.GetChild(0).transform.gameObject.SetActive(false);
        redLight1.transform.GetChild(0).transform.gameObject.SetActive(false);
        redLight2.transform.GetChild(0).transform.gameObject.SetActive(false);
    }
}
