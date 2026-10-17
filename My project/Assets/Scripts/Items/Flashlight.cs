using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Flashlight: ItemHandler
{
    public Light light;
   
    private void Update()
    {
        if (IsInBackpack)
        {
            Function();
            ItemDescription("Left click to turn on!");
        }
    }
    private void Function()
    {
        if (Input.GetMouseButtonDown(0))
        {
            LightOn();
        }
    }
    private void LightOn()
    {
        if(light.enabled == true)
        {
            light.enabled = false;
        }
        else
        {
            light.enabled = true;
        }
    }
}
