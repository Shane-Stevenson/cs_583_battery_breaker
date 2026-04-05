using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class EnergySystem : MonoBehaviour
{
    [Header("Settings")]
    public int maxEnergy = 5;
    private int _currentEnergy;

    [Header("UI References")]
    public GameObject pipPrefab;
    public Transform energyContainer;
    public Color activeColor = Color.cyan;
    public Color inactiveColor = Color.gray;

    private List<Image> _pipImages = new List<Image>();

    void Start()
    {
        _currentEnergy = maxEnergy;
        InitializeUI();
    }

    void InitializeUI()
    {
        // Clear any old pips (useful for upgrades later)
        foreach (Transform child in energyContainer) Destroy(child.gameObject);
        _pipImages.Clear();

        // Create the pips based on maxEnergy
        for (int i = 0; i < maxEnergy; i++)
        {
            GameObject newPip = Instantiate(pipPrefab, energyContainer);
            _pipImages.Add(newPip.GetComponent<Image>());
        }
        UpdateUI();
    }

    public bool UseEnergy(int amount)
    {
        if (_currentEnergy >= amount)
        {
            _currentEnergy -= amount;
            UpdateUI();
            return true; // Success!
        }
        
        Debug.Log("Not enough energy!");
        return false; // Not enough energy
    }

    public void RefillEnergy()
    {
        _currentEnergy = maxEnergy;
        UpdateUI();
    }

    // This handles the "Upgrade" logic later
    public void IncreaseMaxEnergy(int amount)
    {
        maxEnergy += amount;
        InitializeUI(); 
    }

    void UpdateUI()
    {
        for (int i = 0; i < _pipImages.Count; i++)
        {
            // If the index is less than current energy, it's "on"
            if (i < _currentEnergy)
                _pipImages[i].color = activeColor;
            else
                _pipImages[i].color = inactiveColor;
        }
    }
}