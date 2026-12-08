using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    public int maxEnergy = 5;
    public int currentEnergy;

    public bool IsFull => currentEnergy >= maxEnergy;

    public void AddEnergy(int amount)
    {
        if (amount <= 0) return;

        currentEnergy = Mathf.Clamp(currentEnergy + amount, 0, maxEnergy);
        Debug.Log("Player Energy: " + currentEnergy + "/" + maxEnergy);
    }

    public bool CanHeal(PlayerHealth playerHealth)
    {
        return IsFull && playerHealth != null && playerHealth.currentHealth < playerHealth.maxHealth;
    }

    public bool UseHeal(PlayerHealth playerHealth)
    {
        if (!CanHeal(playerHealth)) return false;

        bool healed = playerHealth.Heal(playerHealth.maxHealth);
        if (!healed) return false;

        currentEnergy = 0;
        Debug.Log("Energy heal used.");
        return true;
    }

    public void ResetEnergy()
    {
        currentEnergy = 0;
    }
}
