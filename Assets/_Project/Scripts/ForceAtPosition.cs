using UnityEngine;

public class ForceAtPosition : MonoBehaviour
{
    [SerializeField] private float force = 5f;
    [SerializeField] private float rayMaxDistance;
    [SerializeField] private float sphereRadius = 0.5f;

    private Camera cameraMain;

    private void Awake()
    {
        cameraMain = Camera.main;
    }

    private void ObjectPusher()
    {
        Ray ray = cameraMain.ScreenPointToRay(Input.mousePosition);
        Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, rayMaxDistance);

        ForceApplication(ray, hit);
    }

    private void ForceApplication(Ray ray, RaycastHit hit)
    {
        if (hit.rigidbody != null)
        {
            hit.rigidbody.AddForceAtPosition(ray.direction * force, hit.point, ForceMode.Impulse);
        }
        else { Debug.Log("L'oggetto colpito non ha rigidbody o non hai colpito nulla!)"); }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ObjectPusher();
        }
    }
}
