using UnityEngine;

public class Instantiator2D : MonoBehaviour
{
    [Header ("Settings")]
    [SerializeField] private GameObject objToInstantiate;
    [SerializeField] private Transform InstantiatorPos;

    [Header ("Instantiator info")]
    [SerializeField] private int columns;
    [SerializeField] private int rows;
    [SerializeField] private float offsetX;
    [SerializeField] private float offsetZ;

    private void Start()
    {
        for (int i = 0; i < columns; i++)
        {
            for (int j = 0; j < rows; j++)
            {
                GameObject Instantiator = Instantiate(objToInstantiate);
                Instantiator.transform.position = new Vector3
                    (InstantiatorPos.position.x +
                    offsetX * i, InstantiatorPos.position.y, 
                    InstantiatorPos.position.z + offsetZ * j);
            }
        }
    }
}
