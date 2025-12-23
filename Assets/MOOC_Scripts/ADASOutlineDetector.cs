using UnityEngine;

public class ADASOutlineDetector : MonoBehaviour
{
    [Header("Zone Center Offset (Local Space)")]
    public Vector3 zoneCenterOffset = new Vector3(0f, 0f, 1.5f);

    [Header("Detection Area")]
    public float rangeX = 6f;
    public float rangeZ = 20f;

    [Header("Targets")]
    public Outline[] otherCarOutlines;

    void Update()
    {
        foreach (var outline in otherCarOutlines)
        {
            if (outline == null) continue;

            // Vị trí xe khác trong local space OwnCar
            Vector3 localPos =
                transform.InverseTransformPoint(outline.transform.position);

            // Dịch về tâm zone
            localPos -= zoneCenterOffset;

            bool inX = Mathf.Abs(localPos.x) <= rangeX;
            bool inZ = localPos.z >= 0 && localPos.z <= rangeZ;

            outline.enabled = inX && inZ;
        }
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Matrix4x4 old = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.DrawWireCube(
            zoneCenterOffset + new Vector3(0, 0, rangeZ / 2),
            new Vector3(rangeX * 2, 0.1f, rangeZ)
        );

        Gizmos.matrix = old;
    }
#endif
}
