using UnityEngine;

public class BackdropOffset : MonoBehaviour
{
    SpriteRenderer backDropRenderer;
    [SerializeField] float speed = 1;
    float offset = 0;

    void Start()
    {
        backDropRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        offset += Time.deltaTime * speed;
        backDropRenderer.material.mainTextureOffset = new Vector2(offset, 0);
    }
}
