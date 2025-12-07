using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // ステータス
    public int money = 1000;
    public int level = 1;
    public int atk = 10;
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
        if (money >= cost)
        {
            money -= cost;
            level++;
            UpdateUI();
        }
    }

    public void BuyAttack()
    {
        int cost = 150;
        if (money >= cost)
        {
            money -= cost;
            atk += 5;
            UpdateUI();
        }
    }

    public void BuySkill()
    {
        int cost = 300;
        if (money >= cost && !hasSkill)
        {
            money -= cost;
            hasSkill = true;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        moneyText.text = $"所持金：{money}G";
        statusText.text = $"Lv {level}　ATK {atk}　SKILL: {(hasSkill ? "あり" : "なし")}";
    }
}