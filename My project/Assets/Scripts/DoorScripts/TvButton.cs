using UnityEngine;

public class TvButton : ButtonHandler
{
    public GameObject door;
    public GameObject gunsterObject;
    [SerializeField] private AudioSource soundOpen;
    void Update()
    {
        
    }
    public override void ButtonPressed()
    {
        if (isActive)
        {
            base.ButtonPressed();
            door.GetComponent<Animator>().Play("PrisonGateAnimation");
            isActive = false;
            Destroy(gunsterObject, 3);
            soundOpen.GetComponent<AudioSource>().Play();
        }
    }
}
