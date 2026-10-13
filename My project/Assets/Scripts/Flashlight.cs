using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Flashlight : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool isOn = false;
    public KeyCode key = KeyCode.Q;
    private Light flashLight;
    void Start()
    {
        flashLight = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(key))
        {
            if (!isOn)
            {
                flashLight.enabled = true;
                isOn = true;
            }
            else
            {
                flashLight.enabled = false;
                isOn = false;
            }
        }
    }
}
