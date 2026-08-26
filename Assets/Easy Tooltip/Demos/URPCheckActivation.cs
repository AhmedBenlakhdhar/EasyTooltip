using UnityEngine;
using UnityEngine.Rendering;

public class URPCheckActivation : MonoBehaviour
{
    public bool isActiveInURP = false;

    void Start()
    {
        gameObject.SetActive(isActiveInURP);
        if (!IsURP()) gameObject.SetActive(!isActiveInURP);
    }

    public static bool IsURP()
    {
        var pipeline = GraphicsSettings.currentRenderPipeline;
        return pipeline != null && pipeline.GetType().Name.Contains("UniversalRenderPipelineAsset");
    }
}