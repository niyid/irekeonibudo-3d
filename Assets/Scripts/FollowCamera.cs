using UnityEngine;

/// Follows the player at a fixed world-space offset. Movement input is
/// world-relative, so the camera must not rotate with the character.
public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 6f, -8f);

    void LateUpdate()
    {
        if (target != null) transform.position = target.position + offset;
    }
}
