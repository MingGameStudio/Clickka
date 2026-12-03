using UnityEngine;
using TMPro;

public class AmplifierManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] ButtonScript button;
    [SerializeField] MoneyManager moneyManager;
    [SerializeField] TextMeshProUGUI IncomeAmplifierCostText;
    // the UI text element that displays the current level of the income amplifier.
    [SerializeField] TextMeshProUGUI IncomeAmplifierLevelText;
    // the UI text element that displays the current cost of the income amplifier.

    [Header("Amplifier Settings")]
    [SerializeField] float AmplifierCost;
    // the current price of the amplifier, which will be updated after each purchase.
    [SerializeField] float CostMultiplier = 2f;
    private float incomeAmplifierLevel = 1;
    private float maxIncomeAmplifierLevel = 5;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IncomeAmplifierCostText.text = "Cost: $" + AmplifierCost;
        // the previous line sets the text of the AmplifierText UI element to display 
        // the price of the amplifier, prefixed with a dollar sign.

        // the amplified amount is calculated by multiplying the current income by the IncomeAmplifierMultiplier.
        IncomeAmplifierLevelText.text = "Level: " + incomeAmplifierLevel;
    }

    public void BuyIncomeAmplifier()
    {
        if (incomeAmplifierLevel >= maxIncomeAmplifierLevel)
        {
            Debug.Log("You have reached the maximum level for this amplifier.");
            return;
            
        }
        else if (moneyManager.money >= AmplifierCost)
        {
            moneyManager.IncreaseMoney(-AmplifierCost);
            // this line deducts the cost of the amplifier from the player's current money 
            // by calling the IncreaseMoney method with a negative value.
            AmplifierCost = CostMultiplier * AmplifierCost;
            // this line increases the price of the amplifier for the 
            // next purchase by multiplying the current price by the priceMultiplier.

            AmplifierCost = Mathf.Round(AmplifierCost * 100)/100;
            // this line rounds the new price to two decimal places.
            IncomeAmplifierCostText.text = "Cost: $" + AmplifierCost;
            // this line updates the UI text to display the new cost of the amplifier.
            incomeAmplifierLevel++;
            // this line updates the UI text to display the new level of the amplifier.
            IncomeAmplifierLevelText.text = "Level: " + incomeAmplifierLevel;
            // this line updates the UI text to display the new level of the amplifier.



            // The actual function of this button:
            button.moneyPerClickMultiplier ++;
        }
        else
        {
            Debug.Log("Fucking broke ass bitch, you can't afford this shit");
        }
    
    }
}
