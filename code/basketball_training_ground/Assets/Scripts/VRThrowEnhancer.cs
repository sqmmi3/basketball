using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(AudioSource))]
public class VRThrowEnhancer : MonoBehaviour
{
    public int frameCount = 10;
    public float throwMultiplier = 2.5f;
    public float arc = 1.5f;
    public float angularVelocityMultiplier = 3.3f;
    public float tangentialVelocityScale = 3.5f;
    public float magnusCoefficient = 0.02f;
    public float airResistance = 0.15f;
    public float spinDecay = 0.05f;
    public Transform hoopTarget;
    public float maxTotalVelocity = 20.0f;
    [Range(0f, 0.5f)] public float magnetismStrength = 0.5f;
    public float maxHorizontalAngle = 35f;
    public float targetHeighOffset = 0.1f;
    [Range(0f, 0.2f)] public float baseWeightHaptic = 0.08f;
    public float accelerationHapticScale = 0.02f;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private IXRInteractor currentInteractor;

    private Queue<Vector3> velocityBuffer = new Queue<Vector3>();
    private Queue<Vector3> angularVelocityBuffer = new Queue<Vector3>();

    private Vector3 lastPosition;
    private Quaternion lastRotation;
    private bool isBeingHeld = false;

    public AudioClip throwSound;
    private AudioSource audioSource;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        grabInteractable.throwOnDetach = false;

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void Start()
    {
        if (hoopTarget == null)
        {
            GameObject foundHoop = GameObject.Find("HoopCenterTarget");
            if (foundHoop != null)
            {
                hoopTarget = foundHoop.transform;
            }
        }
        rb.linearDamping = airResistance;
        rb.angularDamping = spinDecay;
    }

    //public void ManualGrabStart()
    //{
    //    OnGrab(null);
    //}

    //public void ManualRelease()
    //{
    //    OnRelease(null);
    //}

    private void OnGrab(SelectEnterEventArgs args)
    {
        isBeingHeld = true;
        if (args != null) currentInteractor = args.interactorObject;
        velocityBuffer.Clear();
        angularVelocityBuffer.Clear();
        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isBeingHeld = false;
        if (currentInteractor is XRBaseInputInteractor inputInteractor) inputInteractor.SendHapticImpulse(0.5f, 0.1f);
        currentInteractor = null;
        audioSource.PlayOneShot(throwSound);
        ApplyPhysics();
    }

    void FixedUpdate()
    {
        if (isBeingHeld)
        {
            TrackMovement();
            ApplyWeightHaptics();
        } else
        {
            SimulateMagnusEffect();
        }
    }

    private void SimulateMagnusEffect()
    {
        if (rb.linearVelocity.magnitude < 0.1f) return;

        Vector3 magnusForce = Vector3.Cross(rb.angularVelocity, rb.linearVelocity) * magnusCoefficient;
        rb.AddForce(new Vector3(0, magnusForce.y, 0), ForceMode.Acceleration);
    }

    private void ApplyWeightHaptics()
    {
        if (currentInteractor is XRBaseInputInteractor inputInteractor)
        {
            float speed = GetAverage(velocityBuffer).magnitude;
            float intensity = baseWeightHaptic + (speed * accelerationHapticScale);
            intensity = Mathf.Clamp(intensity, 0, 1.0f);
            inputInteractor.SendHapticImpulse(intensity, Time.fixedDeltaTime);
        }
    }

    private void TrackMovement()
    {
        Vector3 currentVelocity = (transform.position - lastPosition) / Time.fixedDeltaTime;
        
        Quaternion rotation = transform.rotation * Quaternion.Inverse(lastRotation);
        rotation.ToAngleAxis(out float angle, out Vector3 axis);
        angle *= Mathf.Deg2Rad;
        Vector3 currentAngularVelocity = (axis * angle) / Time.fixedDeltaTime;

        velocityBuffer.Enqueue(currentVelocity);
        angularVelocityBuffer.Enqueue(currentAngularVelocity);

        if (velocityBuffer.Count > frameCount) velocityBuffer.Dequeue();
        if (angularVelocityBuffer.Count > frameCount) angularVelocityBuffer.Dequeue();

        lastPosition = transform.position;
        lastRotation = transform.rotation;
    }

    private void ApplyPhysics()
    {
        Vector3 avgVelolcity = GetAverage(velocityBuffer);
        Vector3 avgAngularVelocity = GetAverage(angularVelocityBuffer);

        Transform attachPoint = grabInteractable.attachTransform != null ? grabInteractable.attachTransform : transform;
        Vector3 radiusVector = rb.worldCenterOfMass - attachPoint.position;
        Vector3 tangentialVolecity = Vector3.Cross(avgAngularVelocity, radiusVector) * tangentialVelocityScale;

        Vector3 finalVolecity = (avgVelolcity + tangentialVolecity) * throwMultiplier;
        finalVolecity.y *= arc;

        if (hoopTarget != null && magnetismStrength > 0)
        {
            Vector3 targetPosition = hoopTarget.position + (Vector3.up * targetHeighOffset);
            Vector3 directionToHoop = (targetPosition - transform.position).normalized;
            Vector3 horizontalVolecity = new Vector3(finalVolecity.x, 0, finalVolecity.z).normalized;
            Vector3 horizontalTarget = new Vector3(directionToHoop.x, 0, directionToHoop.z).normalized;

            float angleDiff = Vector3.Angle(horizontalVolecity, horizontalTarget);

            if (angleDiff < maxHorizontalAngle)
            {
                float currentSpeed = finalVolecity.magnitude;

                Vector3 assistedDir = Vector3.Slerp(
                    finalVolecity.normalized,
                    directionToHoop,
                    magnetismStrength
                );
                finalVolecity = assistedDir * currentSpeed;
            }
        }

        if (finalVolecity.magnitude > maxTotalVelocity)
        {
            finalVolecity = finalVolecity.normalized * maxTotalVelocity;
        }

        rb.linearVelocity = finalVolecity;
        rb.angularVelocity = avgAngularVelocity * angularVelocityMultiplier;
        rb.maxAngularVelocity = 100f;

        float releaseSpeed = finalVolecity.magnitude;
        float spinSpeed = rb.angularVelocity.magnitude;
        Debug.Log($"<color=cyan>[Physics]</color> <b>Release Speed:</b> {releaseSpeed:F2} m/s | <b>Backspin:</b> {spinSpeed:F1} rad/s");
    }

    private Vector3 GetAverage(Queue<Vector3> buffer)
    {
        if (buffer.Count == 0) return Vector3.zero;
        Vector3 sum = Vector3.zero;
        foreach (Vector3 v in buffer) sum += v;
        return sum / buffer.Count;
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
            grabInteractable.selectExited.RemoveListener(OnRelease);
        }
    }
}
