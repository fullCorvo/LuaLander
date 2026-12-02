using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCameraZoom2D : MonoBehaviour
{
    private const float NORMAL_ORTHOGRAPHIC_SIZE = 10f;

    public static CinemachineCameraZoom2D Instance { get; private set; }

    [SerializeField] CinemachineCamera cinemachineCamera;

    private float targetOrthographicSize = 10f;

    private void Awake() {
        Instance = this;
    }

    private void Update() {
        float zoomSpeed = 2f; 
        cinemachineCamera.Lens.OrthographicSize = Mathf.Lerp(cinemachineCamera.Lens.OrthographicSize, targetOrthographicSize, Time.deltaTime * zoomSpeed);
    }

    public void SetTartgetOrthographicSize(float targetOrthographicSize) {
        this.targetOrthographicSize = targetOrthographicSize;
    }

    public void SetNormalOrthographicSize() {
        SetTartgetOrthographicSize(NORMAL_ORTHOGRAPHIC_SIZE);  
    }
}
