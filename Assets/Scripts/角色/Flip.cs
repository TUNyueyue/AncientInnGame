using UnityEngine;

public class Flip : MonoBehaviour
{
    Transform target;
     Vector2 lastPos;

    void Start()
    {
        target = GetComponent<Transform>();

        if (!target) target = transform;
        lastPos = target.position;
    }

    void Update()
    {
        Vector2 delta = (Vector2)target.position - lastPos;
        if (delta.x != 0f)
            target.localScale = new Vector3(-Mathf.Sign(delta.x) * Mathf.Abs(target.localScale.x), target.localScale.y, target.localScale.z);
        lastPos = target.position;
    }
}