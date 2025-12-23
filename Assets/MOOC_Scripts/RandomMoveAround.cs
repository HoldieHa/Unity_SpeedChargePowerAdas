using UnityEngine;

public class RandomMoveAround : MonoBehaviour
{
    [Header("Move Setting")]
    public float moveSpeed = 0.89f;
    public float arriveDistance = 0.1f;

    [Header("Random Area")]
    public float rangeX = 30f;   // biên độ ngang
    public float rangeZ = 10f;   // biên độ dọc

    private Vector3 targetPos;
    private Vector3 originPos;   // 🔹 vị trí ban đầu

    void Start()
    {
        originPos = transform.position; // lưu vị trí gốc
        PickNewTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPos) < arriveDistance)
        {
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        float randX = Random.Range(-rangeX, rangeX);
        float randZ = Random.Range(-rangeZ, rangeZ);

        // 🔹 target luôn nằm quanh vị trí ban đầu
        targetPos = originPos + new Vector3(randX, 0f, randZ);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            Application.isPlaying ? originPos : transform.position,
            new Vector3(rangeX * 2, 0.1f, rangeZ * 2)
        );
    }
#endif
}
