using System;
using UnityEngine;

namespace Guidance
{
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter),  typeof(MeshRenderer))]
    public class VisionCone : MonoBehaviour
    {
        [SerializeField][Range(1f, 50f)] public float radius = 10f;
        [SerializeField][Range(1f, 360f)] public float angle = 90f;
        [SerializeField][Range(0.01f, 1f)] public float height = 0.2f; // the "flatness"
        [SerializeField][Range(3, 64)] public int resolution = 20; // arc smoothness
        
        private Mesh mesh;
        
        void Awake()
        {
            mesh = new Mesh();
            GetComponent<MeshFilter>().mesh = mesh;
            DrawVisionCone();
        }

        void Update()
        {
            
        }

        private void OnValidate()
        {
            if (mesh == null)
            {
                return;
            }
            
            DrawVisionCone();
        }

        void DrawVisionCone()
        {
            int vertCount = resolution + 2; // arc verts + center + first arc point
            Vector3[] verts = new Vector3[vertCount];
            int[] triangles = new int[resolution * 3];

            // center of the cone
            verts[0] = Vector3.zero;

            float halfAngle = angle / 2f;
            float angleStep = angle / resolution;

            for (int i = 0; i <= resolution; i++)
            {
                float currentAngle = -halfAngle + angleStep * i;
                float rad = Mathf.Deg2Rad * currentAngle;

                verts[i + 1] = new Vector3(
                    Mathf.Sin(rad) * radius,
                    0f,              // flat on XZ, height controlled by scale
                    Mathf.Cos(rad) * radius
                );
            }

            // build triangles (fan from center)
            for (int i = 0; i < resolution; i++)
            {
                triangles[i * 3 + 0] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }

            mesh.Clear();
            mesh.vertices = verts;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();

            // control flatness via Y scale
            transform.localScale = new Vector3(1f, height, 1f);
        }
    }
}
