
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[Serializable]
[VolumeComponentMenu("Post-processing/Custom/Night Vision")]
public sealed class NightVisionPostProcess : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    [Header("Night Vision")]

    public ClampedFloatParameter intensity = new ClampedFloatParameter(0f, 0f, 1f);

    public ColorParameter tint = new ColorParameter(new Color(174f / 255f, 187f / 255f, 160f / 255f));

    public ClampedFloatParameter brightness = new ClampedFloatParameter(1.3f, 0f, 3f);

    [Header("Vignette")]

    public ClampedFloatParameter vignette = new ClampedFloatParameter(0.65f, 0f, 1f);

    public ClampedFloatParameter vignetteSize = new ClampedFloatParameter(0.45f, 0.1f, 1f);

    [Header("Light Response")]

    public ClampedFloatParameter lightLift = new ClampedFloatParameter(0.8f, 0f, 1f);

    public ClampedFloatParameter lightThreshold = new ClampedFloatParameter(0.35f, 0f, 2f);

    public ClampedFloatParameter lightSoftness = new ClampedFloatParameter(0.4f, 0.01f, 2f);

    private Material material;

    private const string ShaderName = "Hidden/OutlastTest/NightVision";

    public bool IsActive()
    {
        return active && material != null && intensity.value > 0.001f;
    }

    public override CustomPostProcessInjectionPoint injectionPoint => CustomPostProcessInjectionPoint.AfterPostProcess;

    public override void Setup()
    {
        Shader shader = Shader.Find(ShaderName);

        if (shader != null)
            material = new Material(shader);
        else
            Debug.LogError("Night Vision shader not found: " + ShaderName);
    }

    public override void Render(
        CommandBuffer cmd,
        HDCamera camera,
        RTHandle source,
        RTHandle destination)
    {
        if (material == null)
            return;

        material.SetFloat("_Intensity", intensity.value);
        material.SetColor("_Tint", tint.value);
        material.SetFloat("_Brightness", brightness.value);

        material.SetFloat("_Vignette", vignette.value);
        material.SetFloat("_VignetteSize", vignetteSize.value);

        material.SetFloat("_LightLift", lightLift.value);
        material.SetFloat("_LightThreshold", lightThreshold.value);
        material.SetFloat("_LightSoftness", lightSoftness.value);

        cmd.Blit(source, destination, material, 0);
    }

    public override void Cleanup()
    {
        CoreUtils.Destroy(material);
    }
}
