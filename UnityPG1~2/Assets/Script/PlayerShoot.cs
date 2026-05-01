using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("’e")]
    public GameObject bulletPrehab;

    [Header("”­ŽËˆÊ’u")]
    public Transform firePoint;

    [Header("”­ŽËŠÔŠu")]
    public float fireCooldown = 0.2f;

    private float fireTimer = 0f;

    private void Update()
    {
        if(fireTimer>0f)
        {
            fireTimer-=Time.deltaTime;
        }
    }
    public void OnFire(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (fireTimer > 0f) return;

        Shoot();

        fireTimer = fireCooldown;
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrehab, firePoint.position, firePoint.rotation);
        Bullet bulletScript=bullet.GetComponent<Bullet>();

        bulletScript.Setup(transform.forward);
    }
}
