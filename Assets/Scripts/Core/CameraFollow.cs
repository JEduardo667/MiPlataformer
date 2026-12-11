using UnityEngine;

namespace platform.Core
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] Transform target;
        [SerializeField] Vector2 offset = new Vector2(0f, 1.5f);
        [SerializeField] float smoothTime = 0.12f; 

        float initialZ;
        Vector3 currentVelocity;

        void Awake()
        {
            initialZ = transform.position.z;

            if (target == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null)
                {
                    target = playerObj.transform;
                }
            }
        }

        public void SnapToTarget()
        {
            if (target == null) return;

            currentVelocity = Vector3.zero;
            transform.position = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                initialZ
            );
        }

        void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = new Vector3(
                target.position.x + offset.x,
                target.position.y + offset.y,
                initialZ
            );

            if (smoothTime <= 0f)
            {
                transform.position = desiredPosition;
            }
            else
            {
                transform.position = Vector3.SmoothDamp(
                    transform.position,
                    desiredPosition,
                    ref currentVelocity,
                    smoothTime
                );
            }
        }
    }
}
