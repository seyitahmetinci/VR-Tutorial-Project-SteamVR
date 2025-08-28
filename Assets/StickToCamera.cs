using UnityEngine;

/// Keeps a hand model anchored to the HMD (Main Camera) with local-space offsets.
/// Perfect for XR Device Simulator when you just want hands to ride with the camera.
[DisallowMultipleComponent]
public class StickToCamera : MonoBehaviour
{
    [Header("HMD / Main Camera")]
    public Transform TargetCamera;

    [Header("Offsets in camera local space")]
    public Vector3 PositionOffset = new Vector3(-0.18f, -0.12f, 0.45f); // good starting point for LEFT hand
    public Vector3 RotationOffsetEuler = Vector3.zero;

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

        // Desired pose relative to the camera
        Vector3 desiredPos = TargetCamera.TransformPoint(PositionOffset);
        Quaternion desiredRot = TargetCamera.rotation * _rotOffset;

        if (SmoothFollow)
        {
            transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * PositionLerpSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, Time.deltaTime * RotationLerpSpeed);
        }
        else
        {
            transform.SetPositionAndRotation(desiredPos, desiredRot);
        }
    }

    void OnValidate()
    {
        _rotOffset = Quaternion.Euler(RotationOffsetEuler);
    }
}