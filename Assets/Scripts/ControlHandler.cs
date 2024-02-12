using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlHandler : MonoBehaviour
{
    public GameObject pinBallPrefab;
    public float pinBallSpawnY = 0.5f;
    public float rotationRate = 20, maxTilt = 10;

    [Range(0, 1)] public float cameraTiltFactor = 0.3f;


    private float TILT_SENSITIVITY = 3f;
    private bool JOYSTICK_TILTSTATE = true;

    private Transform cameraTransform;
    private Vector3 additiveInput, applyRotation = Vector3.zero;
    private GameObject[] pinBalls;
    private InputHandlingSystem inputs;

    [SerializeField]
    private FloatEventChannelSO OnSpawnBall;
    [SerializeField]
    private VoidEventChannelSO OnPlayerSettingUpdate;

    private void Awake()
    {
        OnSpawnBall.Event += EstablishBallConfiguration;
        OnPlayerSettingUpdate.Event += InActSetting;
        inputs = new InputHandlingSystem();
    }
    private void Start()
    {
        cameraTransform = Camera.main.transform.parent;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        JOYSTICK_TILTSTATE = GameManager.Instance.playerSettings.settings.JoyStick_TiltController;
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
        TILT_SENSITIVITY = GameManager.Instance.playerSettings.settings.tiltSensitivity;
        JOYSTICK_TILTSTATE = GameManager.Instance.playerSettings.settings.JoyStick_TiltController;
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
                Vector3 tiltDir = inputs.FindAction("Accelerometer").ReadValue<Vector3>().normalized;
                tiltDir.z = 0;
                float tiltMag = Mathf.Clamp(tiltDir.magnitude * TILT_SENSITIVITY * 5, -1, 1);
                reading += tiltDir * tiltMag;
            }
        }

        additiveInput = new Vector3(reading.y, 0, -reading.x);
    }
    private void CalculateRotation()
    {
        applyRotation = new Vector3(
            Mathf.Lerp(applyRotation.x, maxTilt * additiveInput.x, Time.fixedDeltaTime * rotationRate),
            Mathf.Lerp(applyRotation.y, maxTilt * additiveInput.y, Time.fixedDeltaTime * rotationRate),
            Mathf.Lerp(applyRotation.z, maxTilt * additiveInput.z, Time.fixedDeltaTime * rotationRate));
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
    }
}
