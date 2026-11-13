using UnityEngine;

public class HealthHandler : MonoBehaviour
{
    [SerializeField] private int playerHealth = 100;
    public int PlayerHealth
    {
        get{return playerHealth;}
    } 
    public void TakeDamage(int damage)
    {
        playerHealth -= damage;
    }
    public void GetHealth(int amount)
    {
        playerHealth += amount;
    }
}
