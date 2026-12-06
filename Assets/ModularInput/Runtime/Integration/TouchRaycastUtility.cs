using UnityEngine;

namespace ModularInput
{
    /// <summary>
    /// Stateless helpers to project screen-space touch coordinates into 3D or 2D world space.
    /// </summary>
    public static class TouchRaycastUtility
    {
        public static bool TryRaycast3D(
            Vector2 screenPosition,
            out RaycastHit hit,
            float maxDistance = float.PositiveInfinity,
            int layerMask = Physics.DefaultRaycastLayers,
            Camera camera = null)
        {
            camera = camera != null ? camera : Camera.main;
            if (camera == null)
            {
                hit = default;
                return false;
            }

            Ray ray = camera.ScreenPointToRay(screenPosition);
            return Physics.Raycast(ray, out hit, maxDistance, layerMask);
        }

        public static bool TryRaycast2D(
            Vector2 screenPosition,
            out RaycastHit2D hit,
            float maxDistance = float.PositiveInfinity,
            int layerMask = Physics2D.DefaultRaycastLayers,
            Camera camera = null)
        {
            camera = camera != null ? camera : Camera.main;
            if (camera == null)
            {
                hit = default;
                return false;
            }

            Ray ray = camera.ScreenPointToRay(screenPosition);
            hit = Physics2D.GetRayIntersection(ray, maxDistance, layerMask);
            return hit.collider != null;
        }

        public static Vector3 ScreenToWorldPointOnPlane(
            Vector2 screenPosition,
            Plane worldPlane,
            Camera camera = null)
        {
            camera = camera != null ? camera : Camera.main;
            if (camera == null)
                return Vector3.zero;

            Ray ray = camera.ScreenPointToRay(screenPosition);
            return worldPlane.Raycast(ray, out float enter) ? ray.GetPoint(enter) : Vector3.zero;
        }
    }
}

