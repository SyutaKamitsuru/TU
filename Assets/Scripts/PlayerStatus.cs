using UnityEngine;
using UnityEngine.UI;

public class PlayerStatus : MonoBehaviour
{
    public int maxHP = 200;
    public int currentHP;
    public Image hpBar;
    public GameObject hpBarParent; // HPバー全体の親（Canvas）
    public float damageMultiplier = 1.0f;

    void Start()
    {
        currentHP = maxHP;
        UpdateHPBar();
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        UpdateHPBar();

        if (currentHP <= 0)
        {
            Die();
        }
    }

    public void UpdateHPBar()
    {
        if (hpBar != null)
        {
            float ratio = (float)currentHP / maxHP;
            hpBar.fillAmount = ratio;

            if (hpBarParent != null)
            {
                hpBarParent.SetActive(ratio < 1f);
            }
        }
    }

    void Die()
    {
        Debug.Log("目の前が真っ暗になった");
        Destroy(gameObject);
    }
}
