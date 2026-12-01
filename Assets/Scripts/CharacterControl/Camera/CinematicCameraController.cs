using UnityEngine;

namespace CharacterControl
{
    public class CinematicCameraController : MonoBehaviour
    {
        [SerializeField] PlayerCoordinator playerCoordinator;

        private CameraCoordinator _camCoordinator=>playerCoordinator.CameraCoordinator;
        private bool wideScreen => !(_camCoordinator?.IsFreeCam ?? true);
        private Camera _camera;
        
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _camera = Camera.main;
        }

        // Update is called once per frame
        void Update()
        {
            float h = wideScreen ? 0.8f : 1f;
            float y = wideScreen ? 0.1f : 0f;

            h = Mathf.Lerp(_camera.rect.height, h, Time.deltaTime * 10f);
            y = Mathf.Lerp(_camera.rect.y, y, Time.deltaTime * 10f);
            _camera.rect =  new Rect(0f, y, 1f, h);
        }
    }
}
