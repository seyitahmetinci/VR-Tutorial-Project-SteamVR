using UnityEngine;

/// Keeps a hand model stuck to a target (XR controller), with optional smoothing.
/// Works great with XR Device Simulator.
[DisallowMultipleComponent]
public class StickToController : MonoBehaviour
{
    [Header("Target to follow (e.g., Left/Right Controller)")]
    public Transform Target;

    [Header("Local offsets (tweak to fit your hand mesh)")]
    public Vector3 PositionOffset = Vector3.zero;
    public Vector3 RotationOffsetEuler = Vector3.zero;

    [Header("Smoothing (optional)")]
    public bool SmoothFollow = true;
    [Range(1f, 50f)] public float PositionLerpSpeed = 20f;
    [Range(1f, 50f)] public float RotationLerpSpeed = 20f;

    Rigidbody _rb;
    Quaternion _rotationOffset;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        // Hands shouldn’t be driven by physics if they’re controller-driven.
        if (_rb)
        {
            _rb.isKinematic = true;
            _rb.useGravity = false;
        }
        _rotationOffset = Quaternion.Euler(RotationOffsetEuler);
    }

    void LateUpdate()
    {
        if (!Target) return;

        // Compute desired pose in world space
        Vector3 desiredPos = Target.TransformPoint(PositionOffset);
        Quaternion desiredRot = Target.rotation * _rotationOffset;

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

    // For quick previews in editor
    void OnValidate()
    {
        _rotationOffset = Quaternion.Euler(RotationOffsetEuler);
    }
}