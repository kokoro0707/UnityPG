using UnityEngine;
public class Enemy : MonoBehaviour
{
    public int hp = 3;
    public int damage = 1;

    public void TakeDamage(int dmg)
    {

        hp -= dmg;

        if (hp <= 0)

        {

            Destroy(gameObject);

        }

    }

    void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {

            PlayerHP player = collision.gameObject.GetComponent<PlayerHP>();

            if (player != null)
            {

                player.TakeDamage(damage);

            }
        }
    }
}
