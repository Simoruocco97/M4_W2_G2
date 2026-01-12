using UnityEngine;

public class BallShooter : MonoBehaviour
{
    [SerializeField] private float shotCooldown = 0.4f;
    [SerializeField] private LayerMask greyWall;
    [SerializeField] private float maxShootDistance = 10f;
    [SerializeField] private float drawLineLife = 1f;
    [SerializeField] private float sphereRadius = 0.5f;

    [Header("Projectile")]
    [SerializeField] private GameObject bullet;
    [SerializeField] private float force = 15f;
    [SerializeField] private float bulletDespawnTime = 5f;

    [Header("ProjectileHole")]
    [SerializeField] private GameObject hole;
    [SerializeField] private float holeDespawnTime = 5f;
    [SerializeField] private LayerMask holeWall;

    private float lastShotTime;
    private Camera cameraMain;

    private void Awake()
    {
        cameraMain = Camera.main;
    }

    private bool CanShoot() => Time.time - lastShotTime > shotCooldown;

    private void Shoot()
    {
        Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);
        Debug.DrawRay(ray.origin, ray.direction * maxShootDistance, Color.red, drawLineLife);

        //controllo se sto cliccando su un muro grigio
        if (Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, maxShootDistance, greyWall))
        {
            Debug.Log("Stai per colpire un muro grigio, non si spara li!");
            return;
        }

        //altrimenti sparo il proiettile
        lastShotTime = Time.time;
        InstantiateBullet(ray);

        if (Physics.SphereCast(ray, sphereRadius, out RaycastHit bulletHit, maxShootDistance, holeWall))    //forse si deve calcolare la gravita
        {
            InstantiateHole(bulletHit);
        }
    }

    private void InstantiateHole(RaycastHit hit)
    {
        Vector3 holePosition = new Vector3(hit.point.x, hit.point.y - (9.8f * Time.deltaTime), hit.point.z - 0.01f);

        GameObject holePref = Instantiate(hole);
        holePref.transform.position = holePosition;

        Quaternion rotation = Quaternion.LookRotation(-hit.normal);
        holePref.transform.rotation = rotation;

        Destroy(holePref, holeDespawnTime);
    }

    private void InstantiateBullet(Ray ray)
    {
        GameObject bulletPref = Instantiate(bullet);
        bulletPref.transform.position = ray.origin;

        Rigidbody rb = bulletPref.GetComponent<Rigidbody>();
        if (rb != null)
            rb.AddForce(ray.direction * force, ForceMode.Impulse);

        Destroy(bulletPref, bulletDespawnTime);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (CanShoot()) Shoot();
        }
    }
}