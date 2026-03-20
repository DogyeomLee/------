using UnityEngine;
using UnityEngine.InputSystem;

public class FollowCamera : MonoBehaviour
{
    public Transform target;  
    public Vector3 offset;    

    void LateUpdate()
    {
        transform.position = target.position + offset;

        transform.LookAt(target.position);
    }
}
