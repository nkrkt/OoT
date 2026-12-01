using UnityEngine;

namespace CharacterControl
{
    public static class CharacterHelpers
    {
        
        
        
        /// <summary>
        /// Which way is the player moving in world space?
        /// </summary>
        /// <param name="context">the context blackboard</param>
        /// <param name="forwardIfNoInput">get a heading forward if the user is not pressing input (useful for rolls)</param>
        /// <returns>a worldspace heading</returns>
        public static Vector3 GetWorldHeading(PlayerCharacterContext context, bool forwardIfNoInput = true)
        {
            var heading = context.heading.normalized;
            if (context.heading.magnitude < 0.001f)
            {
                heading = Vector2.up;
            }

            var worldHeading = 
                context.Stance.Forward * heading.y
                + context.Stance.Right * heading.x;

            //if lookDir is down, use transform.forward for forward axis
            if (forwardIfNoInput && context.heading.magnitude<0.001f)
            {
                worldHeading = context.controller.transform.forward;
            }

            return worldHeading;
        }
        
        /// <summary>
        /// Detect whether the character is grounded (performs a spherecast to detect ground + a raycast to detect angle)
        /// </summary>
        /// <param name="hitInfo">result of the raycast</param>
        /// <param name="aContext">character context blackboard</param>
        /// <returns></returns>
        public static bool Grounded(out RaycastHit hitInfo, out float distance, PlayerCharacterContext context)
        {
            const float lift = 0.05f; // start a little above the lowest sphere's center
            var controller = context.controller;

            // ray starts at the lower sphere's center (plus lift), so subtract this from the hit distance
            float originHeight = controller.radius + lift;
            var origin = controller.transform.position + Vector3.up * originHeight;

            if (!Physics.Raycast(origin, Vector3.down, out hitInfo, Mathf.Infinity,
                    GroundMask, QueryTriggerInteraction.Ignore))
            {
                distance = Mathf.Infinity;   // nothing under the capsule's axis
                return false;
            }

            distance = hitInfo.distance - originHeight;

            return distance < context.properties.maxStepDown
                   && Vector3.Angle(hitInfo.normal, Vector3.up) <= controller.slopeLimit;
        }

        public const float MaxClimbHeight = 2f;
        public const float MaxClimbableSurfaceAngle = 5f;
        public const float MaxJumpToLedgeHeight = 3f;
        private const float TopProbeOffset = 0.1f;
        public static readonly int GroundMask = LayerMask.GetMask("Ground");
        public const string FlatSurfaceTag = "FlatSurface";
        
        public static bool RaycastTop(RaycastHit forwardHit, Vector3 direction, out RaycastHit topHit, float Height)
        {
            float probeHeight = Height+TopProbeOffset;
            return 
                // raycast down to the top of the wall
                Physics.Raycast(
                    origin: forwardHit.point + Vector3.up * probeHeight + direction * 0.1f,
                    direction: Vector3.down,
                    maxDistance:  probeHeight,
                    layerMask: GroundMask,
                    queryTriggerInteraction:QueryTriggerInteraction.Ignore,
                    hitInfo:out topHit )
                && 
                //objects that are climbable need a tag - prevents climbing on stairs and ramps from the side
                topHit.collider.CompareTag(FlatSurfaceTag);        }

        public static bool RaycastForward(PlayerCharacterContext context, Vector3 direction, out RaycastHit forwardHit)
        {
            return Physics.Raycast(
                origin: context.controller.transform.position,
                direction: direction,
                maxDistance: 1f,
                layerMask: GroundMask,
                queryTriggerInteraction:QueryTriggerInteraction.Ignore,
                hitInfo: out forwardHit
            );
        }
    }
}