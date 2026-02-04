using System.Collections;
using UnityEngine;

public class Element_Inst : MonoBehaviour
{
    [SerializeField] GameObject[] elements;
    [SerializeField] Transform refPoint;
    void Start()
    {
        StartCoroutine(CreateElement());
    }

    IEnumerator CreateElement()
    {
        Instantiate(elements[Random.Range(0, elements.Length)], refPoint.position, Quaternion.identity);
        yield return new WaitForSeconds(Random.Range(3, 6));
        StartCoroutine(CreateElement());
    }
}
