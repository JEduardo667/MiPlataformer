using UnityEngine;

namespace platform.Core
{
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float parallaxFactorX = 0.5f;
        [SerializeField, Range(0f, 1f)] float parallaxFactorY = 0.1f;

        Transform cameraTransform;
        Vector3 lastCameraPosition;
        float spriteUnitWidth;

        void Awake()
        {
            if (Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
                lastCameraPosition = cameraTransform.position;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                spriteUnitWidth = sr.bounds.size.x;
            }
        }

        void LateUpdate()
        {
            if (cameraTransform == null) return;

            Vector3 delta = cameraTransform.position - lastCameraPosition;
            transform.position += new Vector3(delta.x * parallaxFactorX, delta.y * parallaxFactorY, 0f);
            lastCameraPosition = cameraTransform.position;

            if (spriteUnitWidth > 0.01f)
            {
                float diffX = cameraTransform.position.x - transform.position.x;
                if (Mathf.Abs(diffX) >= spriteUnitWidth)
                {
                    float offsetX = diffX % spriteUnitWidth;
                    transform.position = new Vector3(cameraTransform.position.x - offsetX, transform.position.y, transform.position.z);
                }
            }
        }
    }
}
