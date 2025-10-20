using UnityEngine;
using UnityEngine.UI;

public class EnemyStatus : MonoBehaviour
{
    public int maxHP = 200;
    public int currentHP;
    public Image hpBar;
    public GameObject hpBarParent;
    public GameObject targetIndicator; // ターゲット表示用オブジェクト

    void Start()
    {
        currentHP = maxHP;
        UpdateHPBar();
        SetTargeted(false);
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

    void UpdateHPBar()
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

    public void SetTargeted(bool isTargeted)
    {
        if (targetIndicator != null)
        {
            targetIndicator.SetActive(isTargeted);
        }
    }

    void Die()
    {
        Debug.Log("モンスター撃破！");
        Destroy(gameObject);
    }
}
