using UnityEngine;
using UnityEngine.Rendering;

public class PlayerCutout : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Camera _camera;

    private static readonly int _centerId = Shader.PropertyToID("_CutoutCenter");
    private static readonly int _enableId = Shader.PropertyToID("_CutoutEnable");

    private void OnEnable() => BindRenderEvents();
    private void OnDisable() => UnbindRenderEvents();

    private void BindRenderEvents()
    {
        RenderPipelineManager.beginCameraRendering += UpdateCutout;
    }

    private void UnbindRenderEvents()
    {
        RenderPipelineManager.beginCameraRendering -= UpdateCutout;
        Shader.SetGlobalFloat(_enableId, 0.0f);
    }

    private void UpdateCutout(ScriptableRenderContext ctx, Camera camera)
    {
        Vector3 viewPort = _camera.WorldToViewportPoint(_target.position);
        if (viewPort.z <= _camera.nearClipPlane) return;

        Shader.SetGlobalVector(_centerId, new Vector4(viewPort.x, viewPort.y, 0.0f, 0.0f));
        Shader.SetGlobalFloat(_enableId, 1.0f);
    }
}
