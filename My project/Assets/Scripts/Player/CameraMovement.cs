using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float sensX = 100f;
    public float sensY = 100f;

    public Transform orientation;

    [SerializeField] private Slider sensitivitySlider;

    float yRotation;
    float xRotation;

    [SerializeField] private GameObject settingsUI;
    private bool settings = false;

    void Start()
    {
        // Load saved sensitivity (100 is the default)
        sensX = PlayerPrefs.GetFloat("Sensitivity", 100f);
        sensY = sensX;

        // Update slider to saved value
        sensitivitySlider.value = sensX;

        // Listen for slider changes
        sensitivitySlider.onValueChanged.AddListener(ChangeSensitivity);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!settings)
        {
            CameraMovementHandler();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (settings == false)
            {
                settingsUI.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                settings = true;
            }
            else
            {
                settingsUI.SetActive(false);
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                settings = false;
            }
        }
    }

    void ChangeSensitivity(float value)
    {
        sensX = value;
        sensY = value;

        // Save sensitivity
        PlayerPrefs.SetFloat("Sensitivity", value);
        PlayerPrefs.Save();
    }

    void CameraMovementHandler()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRotation += mouseX;
        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }
}