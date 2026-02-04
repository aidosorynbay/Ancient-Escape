using UnityEngine;

public class Platform : MonoBehaviour
{
    [SerializeField] float move_speed = -5f;
    void Update()
    {
        transform.position += new Vector3(move_speed, 0, 0) * Time.deltaTime;
        if (transform.position.x < -20)
        {
            Destroy(gameObject);
        }
    }
}
