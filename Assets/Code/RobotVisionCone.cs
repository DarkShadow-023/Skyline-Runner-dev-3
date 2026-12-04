
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RobotVisionCone : MonoBehaviour
{
    [Header("Vision Settings")]
    public Transform viewOrigin;
    public float viewDistance = 15f;

    [Range(1f, 180f)]
    public float fieldOfView = 60f;

    public int segments = 40;

    [Header("Appearance")]
    public Color coneColor = new Color(1f, 0f, 0f, 0.02f);

    private Mesh coneMesh;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();

        CreateMaterial();
        CreateCone();
    }

    void CreateMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("No compatible shader found!");
            return;
        }

        Material material = new Material(shader);

        // Configure transparency for URP
        if (shader.name == "Universal Render Pipeline/Unlit")
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_ZWrite", 0f);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        }
        else
        {
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.renderQueue = 3000;
        }

        material.color = coneColor;

        meshRenderer.material = material;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    void CreateCone()
    {
        if (viewOrigin == null)
        {
            Debug.LogError("RobotVisionCone: Assign View Origin in Inspector!");
            return;
        }

        coneMesh = new Mesh();
        coneMesh.name = "Robot Vision Cone";

        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 6];

        vertices[0] = Vector3.zero;

        for (int i = 0; i <= segments; i++)
        {
            float angle = -fieldOfView / 2f
                + fieldOfView * i / segments;

            float radians = angle * Mathf.Deg2Rad;

            vertices[i + 1] = new Vector3(
                Mathf.Sin(radians) * viewDistance,
                0f,
                Mathf.Cos(radians) * viewDistance
            );
        }

        int t = 0;

        for (int i = 0; i < segments; i++)
        {
            triangles[t++] = 0;
            triangles[t++] = i + 1;
            triangles[t++] = i + 2;

            triangles[t++] = 0;
            triangles[t++] = i + 2;
            triangles[t++] = i + 1;
        }

        coneMesh.vertices = vertices;
        coneMesh.triangles = triangles;
        coneMesh.RecalculateNormals();
        coneMesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = coneMesh;
    }

    void LateUpdate()
    {
        if (viewOrigin == null) return;

        Vector3 forward = viewOrigin.forward;
        forward.y = 0f;

        if (forward.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(forward);
        }
    }

    void OnDestroy()
    {
        if (coneMesh != null)
            Destroy(coneMesh);

        if (meshRenderer != null && meshRenderer.material != null)
            Destroy(meshRenderer.material);
    }
}
