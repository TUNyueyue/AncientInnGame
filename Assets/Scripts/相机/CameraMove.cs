using System.Collections;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("手动移动设置")]
    [SerializeField] float manualSpeed = 5f;

    [Header("平滑移动动画")]
    [SerializeField] float moveDuration = 0.5f;

    [Header("背景边界")]
    [SerializeField] SpriteRenderer bg;

    private Camera cam;
    private float minX, maxX, minY, maxY;
    private bool isMoving = false;

    void Start()
    {
        cam = GetComponent<Camera>();
        GetRect();
    }

    void GetRect()
    {
        Bounds bounds = bg.bounds;
        float left = bounds.min.x;
        float right = bounds.max.x;
        float bottom = bounds.min.y;
        float top = bounds.max.y;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        minX = left + halfWidth;
        maxX = right - halfWidth;
        minY = bottom + halfHeight;
        maxY = top - halfHeight;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            LeftMove();
        if (Input.GetKeyDown(KeyCode.E))
            RightMove();

        if (!isMoving)
            MoveWithKeyboard();

        Restrict();

        if (Input.GetKeyDown(KeyCode.R))
            GetRect();
    }

    public void RightMove()
    {
        StartSmoothMove(maxX);
    }

    public void LeftMove()
    {
        StartSmoothMove(minX);
    }

    void MoveWithKeyboard()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        transform.position += new Vector3(h, v, 0) * manualSpeed * Time.deltaTime;
    }

    void Restrict()
    {
        Vector3 pos = transform.position;
        Bounds bounds = bg.bounds;

        if (minX > maxX)
            pos.x = bounds.center.x;
        else
            pos.x = Mathf.Clamp(pos.x, minX, maxX);

        if (minY > maxY)
            pos.y = bounds.center.y;
        else
            pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }

     void StartSmoothMove(float targetX)
    {
        if (isMoving)
            StopCoroutine(nameof(SmoothMoveTo));
        StartCoroutine(SmoothMoveTo(targetX));
    }

    IEnumerator SmoothMoveTo(float targetX)
    {
        isMoving = true;
        float startX = transform.position.x;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;
            float newX = Mathf.Lerp(startX, targetX, t);
            Vector3 pos = transform.position;
            pos.x = newX;
            transform.position = pos;
            yield return null;
        }

        Vector3 finalPos = transform.position;
        finalPos.x = targetX;
        transform.position = finalPos;
        isMoving = false;
    }
}