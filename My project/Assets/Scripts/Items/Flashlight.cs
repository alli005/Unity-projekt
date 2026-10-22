using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Flashlight: ItemHandler
{
    public Light light;
    private Animator animator;
    private void Start()
    {
        //animator = ItemModel.transform.parent.transform.GetComponent<Animator>();
    }
   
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
        //animator.Play("FlashlightAnimation", 0, 0f);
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
