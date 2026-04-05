using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    public List<UpgradeData> allUpgrades; 
    private Button[] upgradeButtons;
    
    private PlayerController _player;
    private EnergySystem _energy;

    void Awake()
    {
        _player = FindObjectOfType<PlayerController>();
        _energy = FindObjectOfType<EnergySystem>();
        upgradeButtons = GetComponentsInChildren<Button>(true);
    }

    public void PresentUpgrades()
    {
        if (allUpgrades == null || allUpgrades.Count < 3)
        {
            Debug.LogError("You need at least 3 unique UpgradeData assets in the list!");
            return;
        }

        gameObject.SetActive(true);
        Time.timeScale = 0f; 

        // 1. Create a temporary copy of your upgrade pool
        List<UpgradeData> availablePool = new List<UpgradeData>(allUpgrades);

        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            // 2. Pick a random index from the CURRENT pool
            int randomIndex = Random.Range(0, availablePool.Count);
            UpgradeData selectedData = availablePool[randomIndex];

            // 3. Remove it from the pool so it's not available for the next button
            availablePool.RemoveAt(randomIndex);
            
            // 4. Update the Button UI
            TextMeshProUGUI btnText = upgradeButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = selectedData.upgradeName + "\n\n" + selectedData.description;
            }

            // 5. Setup the click event (passing the data we just picked)
            upgradeButtons[i].onClick.RemoveAllListeners();
            upgradeButtons[i].onClick.AddListener(() => ApplyUpgrade(selectedData));
        }
    }

    void ApplyUpgrade(UpgradeData data)
    {
        Debug.Log("Applied Upgrade: " + data.upgradeName);

        // Ensure all your types are handled here
        if (data.type == UpgradeData.UpgradeType.MaxEnergy)
            _energy.IncreaseMaxEnergy((int)data.amount);
        else if (data.type == UpgradeData.UpgradeType.FireRate)
            _player.fireRate += data.amount; // -0.05 makes it faster
        else if (data.type == UpgradeData.UpgradeType.MoveSpeed)
            _player.moveSpeed += data.amount;
        else if (data.type == UpgradeData.UpgradeType.BulletDamage)
            _player.bulletDamage += data.amount;

        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}