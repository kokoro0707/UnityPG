using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerHP : MonoBehaviour
{

    public int maxHP = 5;
    private int currentHP;

    void Start()
    {

        currentHP = maxHP;

    }
    public void TakeDamage(int damage)
    {

        currentHP -= damage;

        Debug.Log("プレイヤーHP: " + currentHP);

        if (currentHP <= 0)
        {

            Die();

        }

    }
    void Die()
    {
        SceneManager.LoadScene("GameOver");
        Debug.Log("ゲームオーバー");
        Destroy(gameObject);
    }
}