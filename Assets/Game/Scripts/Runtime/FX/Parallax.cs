using UnityEngine;

namespace Sunny.FX
{
    /// <summary>
    /// Background layer that follows the camera by a factor (1 = glued to camera, 0 = world-fixed)
    /// and wraps horizontally by one tile width so a tiled sprite never runs out.
    /// </summary>
    public sealed class Parallax : MonoBehaviour
    {
        [SerializeField] float factorX = 0.5f;
        [SerializeField] float factorY = 0.3f;
        [SerializeField] float tileWidth = 24f;

        Transform cam;
        Vector3 startPos;
        Vector3 startCam;

        public void Configure(float fx, float fy, float width) { factorX = fx; factorY = fy; tileWidth = width; }

        void Start()
        {
            cam = Camera.main != null ? Camera.main.transform : null;
            startPos = transform.position;
            startCam = cam != null ? cam.position : Vector3.zero;
        }

        void LateUpdate()
        {
            if (cam == null) return;
            Vector3 c = cam.position;
            float x = startPos.x + (c.x - startCam.x) * factorX;
            if (tileWidth > 0f)
            {
                float k = Mathf.Round((c.x - x) / tileWidth);
                x += k * tileWidth;
            }
            float y = startPos.y + (c.y - startCam.y) * factorY;
            transform.position = new Vector3(x, y, startPos.z);
        }
    }
}
