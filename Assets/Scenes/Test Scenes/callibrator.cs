using Cinemachine.Utility;
using UnityEngine;
using UnityEngine.InputSystem;

public class callibrator : MonoBehaviour
{
    public Transform cylinder,dir,tilt;
    private InputHandlingSystem inputhand;
    private Vector3 reading = Vector3.zero, negative = Vector3.one;
    private Vector3 additiveInput;

    public Quaternion TILT_CALIBRATION { get; private set; }
    private Vector2 Calibration = Vector2.zero;     // x: rotate in x axis, y: rotate in z axis.
    private Vector3 applyRotation;

    // Start is called before the first frame update
    void Awake()
    {
        inputhand = new InputHandlingSystem();
    }
    private void OnEnable()
    {
        inputhand.Enable();
        InputSystem.EnableDevice(Accelerometer.current);
    }
    private void OnDisable()
    {
        inputhand.Disable();
        InputSystem.DisableDevice(Accelerometer.current);
    }

    public void SetCalibration()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
            return;
        if (Accelerometer.current.enabled)
        {
            Vector3 dir = inputhand.FindAction("Accelerometer").ReadValue<Vector3>().normalized;
            reading = new Vector3(Mathf.Abs(dir.x), Mathf.Abs(dir.y), Mathf.Abs(dir.z));
            negative = new Vector3(dir.x / reading.x, dir.y / reading.y, dir.z / reading.z);

            Vector3 angle = new Vector3(
                negative.x * Mathf.Lerp(0, 90, reading.x),
                negative.y * Mathf.Lerp(0, 90, reading.y),
                negative.z * Mathf.Lerp(0, 90, reading.z)
                );
            Calibration = new Vector2(angle.y, angle.x);
            transform.localRotation = Quaternion.Euler(angle.y, 0, angle.x);
        }
    }
    void FixedUpdate()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
            return;
        if (Accelerometer.current.enabled)
        {
            Vector3 dir = inputhand.FindAction("Accelerometer").ReadValue<Vector3>().normalized;

            Vector2 yzPlane = new Vector2(dir.z, dir.y);    // rorate in x-axis
            Vector2 rotatedYZ = new Vector2(
                yzPlane.x * Mathf.Cos(Calibration.x * Mathf.Deg2Rad) - yzPlane.y * Mathf.Sin(Calibration.x * Mathf.Deg2Rad),
                yzPlane.x * Mathf.Sin(Calibration.x * Mathf.Deg2Rad) + yzPlane.y * Mathf.Cos(Calibration.x * Mathf.Deg2Rad)
                );

            Vector2 xyPlane = new Vector2(dir.x, rotatedYZ.x);
            Vector2 rotatedXY = new Vector2(
                xyPlane.x * Mathf.Cos(Calibration.y * Mathf.Deg2Rad) - xyPlane.y * Mathf.Sin(Calibration.y * Mathf.Deg2Rad),
                xyPlane.x * Mathf.Sin(Calibration.y * Mathf.Deg2Rad) + xyPlane.y * Mathf.Cos(Calibration.y * Mathf.Deg2Rad)
                );

            Vector3 tilt = new Vector3(rotatedXY.x,rotatedYZ.y,rotatedXY.y);

            Debug.Log($"Input Dir:{dir} and calibrated Tilt:{tilt}");
            Vector3 dirPos = new Vector3(dir.x,dir.z,dir.y);
            this.dir.position = dirPos;
            Vector3 tiltPos = new Vector3(tilt.x, tilt.z, tilt.y);
            this.tilt.position = tiltPos;


            tilt.z = 0;
            Vector3 tiltDir = tilt.normalized;

            float tiltMag = Mathf.Clamp(tilt.magnitude * 2.85f, -1, 1);

            reading = tiltDir * tiltMag;
            additiveInput = new Vector3(-reading.y, 0, reading.x);

            CalculateRotation();
        }

    }
    private void CalculateRotation()
    {
        float tiltRate = Mathf.Clamp01(Time.fixedDeltaTime * 20);
        float lerpFactor = 1 - Mathf.Pow(1 - tiltRate, 3);
        applyRotation = new Vector3(
                Mathf.Lerp(applyRotation.x, 20 * additiveInput.x, lerpFactor), 0,
                Mathf.Lerp(applyRotation.z, 20 * additiveInput.z, lerpFactor));

        cylinder.rotation = Quaternion.Euler(applyRotation);
    }
}
