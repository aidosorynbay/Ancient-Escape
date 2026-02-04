using UnityEngine;

public class PlatformCreator : MonoBehaviour
{
    [SerializeField] GameObject[] platformPrefab;
    [SerializeField] GameObject lastCreatedPlatform;
    [SerializeField] Transform referencePoint;
    [SerializeField] float spaceBetweenPlatforms = 2f;
    float lastPlatformWidth;
    void Start()
    {
        // lastCreatedPlatform = Instantiate(platformPrefab, referencePoint);
    }

    void Update()
    {
        if (lastCreatedPlatform.transform.position.x < referencePoint.position.x)
        {
            Vector3 targetCreationPoint = new Vector3(referencePoint.position.x + lastPlatformWidth + spaceBetweenPlatforms,
                Random.Range(referencePoint.position.y - 2, referencePoint.position.y + 2), 0);
            lastCreatedPlatform = Instantiate(platformPrefab[Random.Range(0, platformPrefab.Length)], targetCreationPoint, Quaternion.identity);
            BoxCollider2D collider = lastCreatedPlatform.GetComponent<BoxCollider2D>();
            lastPlatformWidth = collider.bounds.size.x;
        }
    }
}

