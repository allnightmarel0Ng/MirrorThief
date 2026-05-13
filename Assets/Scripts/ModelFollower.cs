using UnityEngine;

public class ModelFollower : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + new Vector3(0, -1f, 0);
        transform.rotation = Quaternion.Euler(0, target.eulerAngles.y, 0);
    }
}
