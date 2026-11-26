using UnityEngine;
using Unity.Cinemachine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private CinemachineCamera freelookCam;
    [SerializeField] private CinemachineCamera aimCam;

    [Header("References")]
    [SerializeField] private CinemachineInputAxisController inputAxisController;
    [SerializeField] private GameObject crosshairUI;

    private bool isAiming;
    private AimCameraController aimCamController;

    private void Awake()
    {
        if (aimCam != null)
            aimCamController = aimCam.GetComponent<AimCameraController>();
    }
    
    public void StartAim()
    {
        if (isAiming) return;

        isAiming = true;

        // Switch priority
        aimCam.Priority = 20;
        freelookCam.Priority = 10;

        // Disable freelook input
        if (inputAxisController != null)
            inputAxisController.enabled = false;

        // Enable crosshair
        if (crosshairUI != null)
            crosshairUI.SetActive(true);

        // Snap aim camera
        SnapAimToFreelook();
    }

    public void StopAim()
    {
        if (!isAiming) return;

        isAiming = false;

        // Switch back
        aimCam.Priority = 10;
        freelookCam.Priority = 20;

        // Enable freelook input
        if (inputAxisController != null)
            inputAxisController.enabled = true;

        // Disable crosshair
        if (crosshairUI != null)
            crosshairUI.SetActive(false);

        // Snap freelook
        SnapFreelookBehindPlayer();
    }

    private void SnapAimToFreelook()
    {
        if (aimCamController == null || freelookCam == null)
            return;

        aimCamController.SetYawPitchFromCameraForward(freelookCam.transform);
    }

    private void SnapFreelookBehindPlayer()
    {
        if (freelookCam == null || aimCam == null)
            return;

        var orbitalFollow = freelookCam.GetComponent<CinemachineOrbitalFollow>();
        if (orbitalFollow == null) return;

        Vector3 forward = aimCam.transform.forward;
        float angle = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;

        orbitalFollow.HorizontalAxis.Value = angle;
    }
}