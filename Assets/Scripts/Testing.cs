using UnityEngine;

public class Testing : MonoBehaviour
{
    [SerializeField] private GameObject planePrefab;

    private void Start()
    {
        Instantiate(
            planePrefab,
            Vector3.zero,
            Quaternion.identity
        );
    }
}