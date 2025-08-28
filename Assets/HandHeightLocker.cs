using UnityEngine;

/// Keeps a hand model in front of the camera but LOCKS its height so it never drops.
[DisallowMultipleComponent]
public class HandHeightLocker : MonoBehaviour
{
    public enum HeightMode
    {
        WorldY,            // lock to a fixed world-space Y
        CameraYPlusOffset  // lock to camera's Y + offset
    }

    [Header("Follow")]
    public Transform TargetCamera;                 // assign Main Camera
    public Vector3 PositionOffset = new Vector3(0.18f, 0f, 0.45f); // XZ offset from camera (set X negative for left hand)
    public Vector3 RotationOffsetEuler = Vector3.zero;

    [Header("Height Lock")]
    public HeightMode Mode = HeightMode.WorldY;
    public float WorldY = 1.3f;    // if Mode == WorldY
    public float CameraYOffset = -0.12f; // if Mode == CameraYPlusOffset

    [Header("Smoothing")]
    public bool SmoothFollow = true;
    [Range(1f, 50f)] public float PositionLerpSpeed = 20f;
    [Range(1f, 50f)] public float RotationLerpSpeed = 20f;

    Rigidbody _rb;
    Quaternion _rotOffset;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (_rb)
        {
            _rb.isKinematic = true;
            _rb.useGravity = false;
        }
        _rotOffset = Quaternion.Euler(RotationOffsetEuler);
    }

    void LateUpdate()
    {
        if (!TargetCamera) return;

        // desired position from camera for X/Z
        Vector3 desired = TargetCamera.TransformPoint(PositionOffset);

        // lock height (Y)
        float lockedY = Mode == HeightMode.WorldY
            ? WorldY
            : TargetCamera.position.y + CameraYOffset;

        desired.y = lockedY;

        Quaternion desiredRot = TargetCamera.rotation * _rotOffset;

        if (SmoothFollow)
        {
            transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * PositionLerpSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * RotationLerpSpeed);
        }
        else
        {
            transform.SetPositionAndRotation(desired, desiredRot);
        }
    }

    void OnValidate()
    {
        _rotOffset = Quaternion.Euler(RotationOffsetEuler);
    }
}