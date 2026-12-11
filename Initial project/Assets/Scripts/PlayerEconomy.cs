using UnityEngine;
using TMPro;
public class PlayerEconomy : MonoBehaviour
{

    public static PlayerEconomy Instance;
    public int money;
    public TextMeshProUGUI moneyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        moneyText.text = money.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddMoney(int amount)
    {

        money += amount;
        moneyText.text = money.ToString();

    }
    public void RemoveMoney(int amount)
    {

        money -= amount;
        moneyText.text = money.ToString();

    }
}
