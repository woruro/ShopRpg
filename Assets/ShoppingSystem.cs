using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool hasSkill = false;

    // UI
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI statusText;

    private void Start()
    {
        UpdateUI();
    }

    public void BuyLevel()
    {
        int cost = 200;
        if (PlayerStatus.Money >= cost)
        {
            PlayerStatus.Money -= cost;
            PlayerStatus.Level++;
            UpdateUI();
        }
    }

    public void BuyAttack()
    {
        int cost = 150;
        if (PlayerStatus.Money >= cost)
        {
            PlayerStatus.Money -= cost;
            PlayerStatus.Attack += 5;
            UpdateUI();
        }
    }

    public void BuySkill()
    {
        int cost = 300;
        if (PlayerStatus.Money >= cost && !hasSkill)
        {
            PlayerStatus.Money -= cost;
            hasSkill = true;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        moneyText.text = $"所持金：{PlayerStatus.Money}G";
        statusText.text = $"Lv {PlayerStatus.Level}　ATK {PlayerStatus.Attack}　SKILL: {(hasSkill ? "あり" : "なし")}";
    }
}