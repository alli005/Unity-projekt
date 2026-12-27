using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class CrosshairHandler : MonoBehaviour
{
    
    private TMP_Text chText;
    public GameObject playerCam;
    private TMP_Text titleText;
    private TMP_Text descriptionText;
    private TMP_Text healthText;
    private TMP_Text deathText;
    private Transform groundeditems;
    private HealthHandler healthHandler;
    [SerializeField] private GameObject player;
    void Start()
    {
        groundeditems = GameObject.Find("GroundedItems").transform;
        chText = GetComponent<TMP_Text>();
        titleText = transform.parent.Find("Title").GetComponent<TMP_Text>();
        descriptionText = transform.parent.Find("Description").GetComponent<TMP_Text>();
        healthText = transform.parent.Find("Health").GetComponent<TMP_Text>();
        player = GameObject.Find("Player");
        healthHandler = player.GetComponent<HealthHandler>();
        deathText = transform.parent.Find("DeathMessage").GetComponent<TMP_Text>();
    }
    void FixedUpdate()
    {
        //print($"HealthHandler:{healthHandler}");
        DisplayHealth(healthHandler.PlayerHealth);
    }
    public void DisplayText(string HitText)
    {
        chText.enabled = true;
        chText.text = HitText;
        if(HitText == "None")
        {
            chText.enabled = false;
        }
    }
    public void DisplayDescription(string inputText)
    {
        descriptionText.text = inputText;
    }
    public void DisplayTitle(string inputText)
    {
        titleText.text = inputText;
    }
    public void DisplayHealth(int health)
    {
        healthText.text = health.ToString();
    }
    public void DisplayDeathText(string killer = " ")
    {
        deathText.gameObject.SetActive(true);
        deathText.text = "You died to " + killer + ". Rest in Piss";
    }
}
