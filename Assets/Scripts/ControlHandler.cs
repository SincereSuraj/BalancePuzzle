using BalancePuzzle.Generator;
using Reusables.ScriptableObjectScripts.EventSystemScripts;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlHandler : MonoBehaviour
{
    public GameObject pinBallPrefab;
    public float pinBallSpawnY = 0.5f;
    public float rotationRate = 20, maxTilt = 10;

    [Range(0, 1)] public float cameraTiltFactor = 0.3f;
    [Range(1, 10)] public float TILT_SENSITIVITY = 3f;
    private Transform cameraTransform;
    private Vector3 additiveInput, applyRotation = Vector3.zero;
    private GameObject[] pinBalls;
    private InputHandlingSystem inputs;

    [SerializeField]
    private FloatEventChannelSO OnSpawnBall;

    private void Awake()
    {
        OnSpawnBall.Event += EstablishBallConfiguration;
        inputs = new InputHandlingSystem();
    }
    private void Start()
    {
        cameraTransform = Camera.main.transform.parent;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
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
    private void FixedUpdate()
    {
        CollectInput();
        CalculateRotation();
        ApplyRotation();
    }
    private void CollectInput()
    {
        Vector3 reading = Vector3.zero;
        if (Application.platform != RuntimePlatform.WindowsPlayer && Application.platform != RuntimePlatform.WindowsEditor)
        {
            if (Accelerometer.current.enabled)
            {
                Vector3 tiltDir = inputs.FindAction("Accelerometer").ReadValue<Vector3>().normalized;
                tiltDir.z = 0;
                float tiltMag = Mathf.Clamp(tiltDir.magnitude * TILT_SENSITIVITY, -1, 1);
                reading = tiltDir * tiltMag;
            }
        }
        else
        {
            reading = inputs.FindAction("JoyStick").ReadValue<Vector2>();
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
    }
}
