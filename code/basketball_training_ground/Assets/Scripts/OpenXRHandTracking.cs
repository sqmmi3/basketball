//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.XR.Hands;

//[RequireComponent(typeof(VRThrowEnhancer))]
//public class OpenXRHandTracking : MonoBehaviour
//{
//    private XRHandSubsystem handSubsystem;
//    private VRThrowEnhancer enhancer;

//    public float grabThreshold = 0.04f;
//    public float interactionRadius = 0.15f;
//    private bool isGrabbing = false;
//    private Handedness activeHand = Handedness.Invalid;

//    private void Awake()
//    {
//        enhancer = GetComponent<VRThrowEnhancer>();
//    }

//    private void Update()
//    {
//        if (handSubsystem == null || !handSubsystem.running)
//        {
//            FindHandSubsystem();
//            return;
//        }
//    }

//    private void FindHandSubsystem()
//    {
//        var descriptors = new List<XRHandSubsystemDescriptor>();
//        SubsystemManager.GetSubsystemDescriptors(descriptors);
//        foreach (var descriptor in descriptors)
//        {
//            var subsystem = descriptor.Create();
//            if (subsystem != null)
//            {
//                handSubsystem = subsystem;
//                handSubsystem.Start();
//                break;
//            }
//        }
//    }

//    private void UpdateHand(XRHand hand, Handedness handedness)
//    {
//        if (!hand.isTracked) return;

//        var palm = hand.GetJoint(XRHandJointID.Palm);
//        var thumbTip = hand.GetJoint(XRHandJointID.ThumbTip);
//        var indexTip = hand.GetJoint(XRHandJointID.IndexTip);

//        if (!palm.TryGetPose(out Pose palmPose) ||
//            !thumbTip.TryGetPose(out Pose thumbPose) ||
//            !indexTip.TryGetPose(out Pose indexPose)) return;

//        float distanceToBall = Vector3.Distance(palmPose.position, transform.position);
//        float pinchDistance = Vector3.Distance(thumbPose.position, indexPose.position);
//        bool isPinching = pinchDistance < grabThreshold;

//        if (!isGrabbing && distanceToBall < interactionRadius && isPinching)
//        {
//            isGrabbing = true;
//            activeHand = handedness;
//            enhancer.ManualGrabStart();
//        }

//        if (isGrabbing && activeHand == handedness)
//        {
//            transform.position = palmPose.position;
//            transform.rotation = palmPose.rotation;

//            if (!isPinching)
//            {
//                isGrabbing = false;
//                activeHand = Handedness.Invalid;
//                enhancer.ManualRelease();
//            }
//        }
//    }
//}
