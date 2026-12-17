using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookAnim : MonoBehaviour
{
    public float duration = 1f;
    Material mat;

    void Start()
    {
        mat = GetComponent<SpriteRenderer>().material;
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        for (float t = 0; t < 1; t += Time.deltaTime / duration)
        {
            mat.SetFloat("_Progress", t);
            yield return null;
        }
        mat.SetFloat("_Progress", 1);
    }
}
