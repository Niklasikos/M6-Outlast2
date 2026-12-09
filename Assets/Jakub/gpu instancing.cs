using UnityEngine;

public class gpuinstancing : MonoBehaviour
{
    public Mesh mesh;
    public Material material;
    public int instanceCount = 10000;
    public Vector3 boundsSize = new Vector3(120, 20, 120);
    private ComputeBuffer argsBuffer;
    private static readonly int OriginPosId = Shader.PropertyToID("_OriginPos");
    void Start()
    {
        if (mesh == null || material == null)
        {
            enabled = false;
            return;
        }
        argsBuffer = new ComputeBuffer(1, 5 * sizeof(uint), ComputeBufferType.IndirectArguments);
        uint[] args = new uint[5];
        args[0] = (uint)mesh.GetIndexCount(0);
        args[1] = (uint)instanceCount;
        args[2] = (uint)mesh.GetIndexStart(0);
        args[3] = (uint)mesh.GetBaseVertex(0);
        args[4] = 0;
        argsBuffer.SetData(args);
    }
    void Update()
    {
        if (argsBuffer == null || mesh == null || material == null) return;

        material.SetVector(OriginPosId, transform.position);

        Bounds bounds = new Bounds(transform.position, boundsSize);
        Graphics.DrawMeshInstancedIndirect(mesh, 0, material, bounds, argsBuffer);
    }
    void OnDisable()
    {
        ReleaseBuffer();
    }
    void OnDestroy()
    {
        ReleaseBuffer();
    }
    private void ReleaseBuffer()
    {
        if (argsBuffer != null)
        {
            argsBuffer.Release();
            argsBuffer = null;
        }
    }
}
