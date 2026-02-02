using UnityEngine;

namespace Gameplay.System
{
    public class GroundChecker : MonoBehaviour
    {
        [Header("Ground Check Settings")]
        public float groundCheckRadius;
        public float rayDistance;
        
        public LayerMask groundLayer;
        
        public Transform groundCheckerL;
        public Transform groundCheckerR;

        [HideInInspector] public bool IsOnGrounded { get; private set; }
        [HideInInspector] public bool IsOnGroundedL { get; private set; }
        [HideInInspector] public bool IsOnGroundedR { get; private set; }
        [HideInInspector] public bool IsOnGroundedB { get; private set; }

        [HideInInspector] public bool RayHitL { get; private set; }
        [HideInInspector] public bool RayHitR { get; private set; }
        
        [HideInInspector] public float SlopeL { get; private set; }
        [HideInInspector] public float SlopeR { get; private set; }

        void Awake()
        {
            IsOnGrounded = false;
            IsOnGroundedL = false;
            IsOnGroundedR = false;
            IsOnGroundedB = false;
            RayHitL = false;
            RayHitR = false;
        }

        void FixedUpdate()
        {
            CheckGround();
        }

        void CheckGround()
        {
            bool sphereTouchL = Physics.CheckSphere(groundCheckerL.position, groundCheckRadius, groundLayer);
            bool sphereTouchR = Physics.CheckSphere(groundCheckerR.position, groundCheckRadius, groundLayer);

            if (sphereTouchL)
            {
                RaycastHit hitL;
                
                bool physicRaycastL = Physics.Raycast(groundCheckerL.position + Vector3.up * 0.1f, Vector3.down, out hitL, rayDistance, groundLayer);

                if (physicRaycastL)
                {
                    RayHitL = true;
                    SlopeL = Vector3.Angle(hitL.normal, Vector3.up);
                }
            }

            if (sphereTouchR)
            {
                RaycastHit hitR;
                
                bool physicRaycastR = Physics.Raycast(groundCheckerR.position  + Vector3.up * 0.1f, Vector3.down, out hitR, rayDistance, groundLayer);

                if (physicRaycastR)
                {
                    RayHitR = true;
                    SlopeR = Vector3.Angle(hitR.normal, Vector3.up);
                }
            }
            
            bool isRayHit = (RayHitL || RayHitR);
            bool isSphereHit = (IsOnGroundedL || IsOnGroundedR);
            
            IsOnGroundedB = (IsOnGroundedL && IsOnGroundedR);
            
            IsOnGrounded = (isRayHit || isSphereHit);
        }
    }
}