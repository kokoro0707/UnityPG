using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 3f;
    public int damage = 1;

    private Vector3 moveDirection;

    public void Setup(Vector3 direction)
    {
        moveDirection = direction.normalized;
        Destroy(gameObject, lifeTime);
    }
    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime; 
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("“–‚½‚Á‚½‘ŠŽè:" + other.name);

        if(other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();


            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
