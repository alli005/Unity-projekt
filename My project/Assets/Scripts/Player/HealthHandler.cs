using Unity.VisualScripting;
using UnityEngine;

public class HealthHandler : MonoBehaviour
{
    [SerializeField] private int playerHealth = 100;
    [SerializeField] private GameObject crossHair;
    [SerializeField] private Camera playerCam;
    public int PlayerHealth
    {
        get{return playerHealth;}
    } 
    public void TakeDamage(int damage, string lastDamager = "Unknown")
    {
        playerHealth -= damage;
        if(playerHealth <= 0)
        {
            PlayerDeath(lastDamager);
        }
    }
    public void GetHealth(int amount)
    {
        playerHealth += amount;
    }
    private void PlayerDeath(string lastDamager)
    {
        transform.GetComponent<PlayerMovement>().enabled = false;
        playerCam.GetComponent<PlayerCameraScript>().enabled = false;
        crossHair.transform.GetChild(1).GetComponent<CrosshairHandler>().DisplayDeathText(lastDamager);
        Time.timeScale = 0.1f;
    }
}
