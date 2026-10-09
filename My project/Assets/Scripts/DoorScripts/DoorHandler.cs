using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public bool open = false;
    public bool locked = false;

    public void Open()
    {
        transform.Rotate(-90, 0, 0);
        open = true;
    }

    public void Close()
    {
        transform.Rotate(90, 0, 0);
    }
}
