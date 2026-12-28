using UnityEngine;

public class PrisonGate : ButtonHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject door;
    [SerializeField] private GameObject soundOpen;
    
    public override void ButtonPressed()
    {
        if (isActive)
        {
            base.ButtonPressed();
            door.GetComponent<Animator>().Play("PrisonGateAnimation");
            isActive = false;
            soundOpen.GetComponent<AudioSource>().Play();
        }
    }
}
