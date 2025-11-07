using System.Collections.Generic;
using UnityEngine;

public class PlayerSnake : MonoBehaviour
{
    public float moveInterval = 0.15f;
    private float timer;

    public GameObject bodyPrefab;
    private List<Transform> bodyParts = new List<Transform>();
    private Queue<Vector3> history = new Queue<Vector3>();

    private Vector3 moveDir = Vector3.right;

    private const float minX = -4.5f;
    private const float maxX = 4.5f;
    private const float minY = -4.5f;
    private const float maxY = 4.5f;

    public void Init(Vector2Int startGridPos)
    {
        Vector3 pos = new Vector3(-4.5f + startGridPos.x, -4.5f + startGridPos.y, 0);
        transform.position = pos;
    }

    void Update()
    {
        InputControl();

        timer += Time.deltaTime;
        if (timer >= moveInterval)
        {
            timer = 0f;
            AutoAvoid();
            Move();
        }
    }

    void InputControl()
    {
        if (Input.GetKeyDown(KeyCode.W)) moveDir = Vector3.up;
        if (Input.GetKeyDown(KeyCode.S)) moveDir = Vector3.down;
        if (Input.GetKeyDown(KeyCode.A)) moveDir = Vector3.left;
        if (Input.GetKeyDown(KeyCode.D)) moveDir = Vector3.right;
    }

    void AutoAvoid()
    {
        Vector3 next = transform.position + moveDir;

        if (!IsInside(next))
        {
            // 優先順位：左 → 右 → 後ろ
            Vector3 left = new Vector3(-moveDir.y, moveDir.x, 0);
            Vector3 right = new Vector3(moveDir.y, -moveDir.x, 0);
            Vector3 back = -moveDir;

            if (IsInside(transform.position + left))
                moveDir = left;
            else if (IsInside(transform.position + right))
                moveDir = right;
            else
                moveDir = back;
        }
    }

    bool IsInside(Vector3 pos)
    {
        return (pos.x >= minX && pos.x <= maxX &&
                pos.y >= minY && pos.y <= maxY);
    }

    void Move()
    {
        history.Enqueue(transform.position);
        transform.position += moveDir;

        // Clampを保険として残す
        float x = Mathf.Clamp(transform.position.x, minX, maxX);
        float y = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(x, y, 0);

        // Body追従
        for (int i = 0; i < bodyParts.Count; i++)
        {
            Vector3 prevPos = history.Peek();
            bodyParts[i].position = prevPos;
            history.Dequeue();
        }
    }

    public void AddBody()
    {
        GameObject part = Instantiate(bodyPrefab, transform.position, Quaternion.identity);
        bodyParts.Add(part.transform);
    }
}
