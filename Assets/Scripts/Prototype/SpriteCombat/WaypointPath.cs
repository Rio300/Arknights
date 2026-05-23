using System.Collections.Generic;
using UnityEngine;

namespace Prototype.SpriteCombat
{
    /// <summary>
    /// Ordered list of waypoints that enemies follow.
    /// Index 0 = spawn, last index = goal.
    /// </summary>
    public class WaypointPath : MonoBehaviour
    {
        [SerializeField] List<Transform> waypoints = new List<Transform>();

        public int Count => waypoints.Count;

        public Transform Get(int index) =>
            index >= 0 && index < waypoints.Count ? waypoints[index] : null;

        public Vector3 GetPosition(int index)
        {
            var wp = Get(index);
            return wp != null ? wp.position : transform.position;
        }

        void OnDrawGizmos()
        {
            if (waypoints == null || waypoints.Count == 0) return;

            for (int i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] == null) continue;

                Gizmos.color = i == 0                   ? Color.green
                             : i == waypoints.Count - 1 ? Color.red
                             : new Color(1f, 0.6f, 0f);
                Gizmos.DrawSphere(waypoints[i].position, 0.22f);

                if (i + 1 < waypoints.Count && waypoints[i + 1] != null)
                {
                    Gizmos.color = new Color(1f, 0.6f, 0f, 0.85f);
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                    DrawArrow(waypoints[i].position, waypoints[i + 1].position);
                }
            }
        }

        static void DrawArrow(Vector3 from, Vector3 to)
        {
            Vector3 dir  = (to - from).normalized;
            Vector3 mid  = Vector3.Lerp(from, to, 0.65f);
            Vector3 perp = new Vector3(-dir.y, dir.x, 0f) * 0.22f;
            Gizmos.DrawLine(mid, mid - dir * 0.35f + perp);
            Gizmos.DrawLine(mid, mid - dir * 0.35f - perp);
        }
    }
}
