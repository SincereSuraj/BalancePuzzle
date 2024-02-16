using DG.Tweening;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlHandler : MonoBehaviour
{
    public GameObject pinBallPrefab;
    public float pinBallSpawnY = 0.5f;
    public float rotationRate = 20, maxTilt = 10;

    [Range(0, 1)] public float cameraTiltFactor = 0.3f;


    private bool JOYSTICK_TILTSTATE = true;

    private Transform cameraTransform;

    private Vector3 TILT_CALIBRATION = Vector3.zero;
    private Vector3 additiveInput, applyRotation = Vector3.zero;

    private GameObject[] pinBalls;
    private InputHandlingSystem inputs;

    [SerializeField]
    private FloatEventChannelSO OnSpawnBall;
    [SerializeField]
    private VoidEventChannelSO OnPlayerSettingUpdate;
    [SerializeField]
    private VoidEventChannelSO OnReadCallibration;
    private void Awake()
    {
        OnSpawnBall.Event += EstablishBallConfiguration;
        OnPlayerSettingUpdate.Event += InActSetting;
        OnReadCallibration.Event += CaptureCallibration;
        inputs = new InputHandlingSystem();
    }
    private void Start()
    {
        cameraTransform = Camera.main.transform.parent;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        JOYSTICK_TILTSTATE = GameManager.Instance.playerSettings.settings.JoyStick_TiltController;
        TILT_CALIBRATION = GameManager.Instance.playerSettings.settings.tiltSensitivity;
    }

    private void EstablishBallConfiguration(float offset)
    {
        pinBalls = new GameObject[GameManager.Instance.BallCount];
        for (int i = 0; i < GameManager.Instance.BallCount; i++)
        {
            Vector2 pos = Random.insideUnitCircle.normalized * offset;
            Vector3 ballPosition = new Vector3(pos.x, pinBallSpawnY, pos.y);
            pinBalls[i] = Instantiate(pinBallPrefab, ballPosition, Quaternion.identity, transform);
        }
    }
    private void InActSetting()
    {
        JOYSTICK_TILTSTATE = GameManager.Instance.playerSettings.settings.JoyStick_TiltController;
    }
    private void CaptureCallibration()
    {
        if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
            return;
        if (Accelerometer.current.enabled)
        {
            TILT_CALIBRATION = inputs.FindAction("Accelerometer").ReadValue<Vector3>();
            TILT_CALIBRATION.z = 0;
            GameManager.Instance.playerSettings.settings.tiltSensitivity = TILT_CALIBRATION;
        }
    }
    private void FixedUpdate()
    {
        CollectInput();
        CalculateRotation();
        ApplyRotation();
    }
    private void CollectInput()
    {
        Vector3 reading = Vector3.zero;
        if (JOYSTICK_TILTSTATE)
        {
            reading = inputs.FindAction("JoyStick").ReadValue<Vector2>();
        }
        else
        {
            if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
                return;
            if (Accelerometer.current.enabled)
            {
                Vector3 tilt = inputs.FindAction("Accelerometer").ReadValue<Vector3>();
                tilt.z = 0;
                tilt -= TILT_CALIBRATION;
                Vector3 tiltDir = tilt.normalized;

                float tiltMag = Mathf.Clamp(tilt.magnitude * 2.85f, -1, 1);

                reading = tiltDir * tiltMag;
            }
        }

        additiveInput = new Vector3(reading.y, 0, -reading.x);
    }
    private void CalculateRotation()
    {
        //applyRotation = new Vector3(
        //    Mathf.Lerp(applyRotation.x, maxTilt, Time.fixedDeltaTime * rotationRate * additiveInput.x),
        //    Mathf.Lerp(applyRotation.y, maxTilt, Time.fixedDeltaTime * rotationRate * additiveInput.y),
        //    Mathf.Lerp(applyRotation.z, maxTilt, Time.fixedDeltaTime * rotationRate * additiveInput.z));

        float t = Mathf.Clamp01(Time.fixedDeltaTime * rotationRate);
        float lerpFactor = 1 - Mathf.Pow(1 - t, 5);
        applyRotation = new Vector3(
                Mathf.Lerp(applyRotation.x, maxTilt * additiveInput.x, lerpFactor), 0,
                Mathf.Lerp(applyRotation.z, maxTilt * additiveInput.z, lerpFactor));
    }
    private void ApplyRotation()
    {
        transform.rotation = Quaternion.Euler(applyRotation);
        cameraTransform.rotation = Quaternion.Euler(-cameraTiltFactor * applyRotation);
    }
    private void OnEnable()
    {
        inputs.Enable();
    }
    private void OnDisable()
    {
        inputs.Disable();
    }
    private void OnDestroy()
    {
        OnSpawnBall.Event -= EstablishBallConfiguration;
        OnPlayerSettingUpdate.Event -= InActSetting;
        OnReadCallibration.Event -= CaptureCallibration;
    }
}
