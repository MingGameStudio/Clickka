using UnityEngine;
using TMPro;
public class PlayerJumpUnlock : MonoBehaviour
{
    [Header("References")]
    [SerializeField] ButtonScript button;
    [SerializeField] MoneyManager moneyManager;
    [SerializeField] PlayerController player;
    [SerializeField] TextMeshProUGUI PlayerJumpCostText;
    [SerializeField] TextMeshProUGUI HasUnlockedPlayerJumpText;
    // the UI text element that displays the current level of the income amplifier.

    [Header("Cost")]
    [SerializeField] float Cost;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerJumpCostText.text = "Cost: $" + Cost;
        HasUnlockedPlayerJumpText.text = "Not Purchased";
    }

    public void BuyPlayerJump()
    {
        if (HasUnlockedPlayerJumpText.text == "Purchased")
        {
            Debug.Log("You cannot upgrade any further");
            return;
        } 
        else if (moneyManager.money >= Cost)
        {
            moneyManager.IncreaseMoney(-Cost);
            player._unlockedJump = true;
            HasUnlockedPlayerJumpText.text = "Purchased";
        }
        else
        {
            Debug.Log("Bro can't even afford a basic feature");
            return;
        }
        
    }
}
