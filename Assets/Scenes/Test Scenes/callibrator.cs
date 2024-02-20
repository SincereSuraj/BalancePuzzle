using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class callibrator : MonoBehaviour
{
    public Transform cylinder;
    private InputHandlingSystem inputhand;
    private Vector3 reading = Vector3.zero,negative = Vector3.one;

    public Quaternion TILT_CALIBRATION { get; private set; }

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
    void FixedUpdate()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
            return;
        if (Accelerometer.current.enabled)
        {
            Vector3 dir = inputhand.FindAction("Accelerometer").ReadValue<Vector3>().normalized;
            reading = new Vector3(Mathf.Abs(dir.x), Mathf.Abs(dir.y), Mathf.Abs(dir.z));
            negative = new Vector3(dir.x/ reading.x, dir.y / reading.y, dir.z / reading.z);

            Vector3 angle = new Vector3(
                negative.x * Mathf.Lerp(0,90,reading.x),
                negative.y * Mathf.Lerp(0,90,reading.y),
                negative.z * Mathf.Lerp(0,90,reading.z)
                );

            Debug.Log(dir + " :: conveter to Euler :: " + angle);
            transform.localRotation = Quaternion.Euler(angle.y , angle.x, 0);
        }
    }
}
