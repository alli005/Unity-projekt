using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float sensX;
    public float sensY;
    public Transform orientation;

    float yRotation;
    float xRotation;
    GameObject ui;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; //Låser musen i mitten
        Cursor.visible = false;
    }
    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX; //tar fram mus inputen för X och Y led.
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // ser till att du inte kan vrida kameran mer än 90 grader upp eller ner.

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0); // roterar cameran
        orientation.rotation = Quaternion.Euler(0, yRotation, 0); // roterar spelaren

        


        if (Input.GetKeyDown(KeyCode.Escape))
        {
           // ui.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        if (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}

