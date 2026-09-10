using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    GameObject ui;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ui.SetActive(true);
        }
    }
}
