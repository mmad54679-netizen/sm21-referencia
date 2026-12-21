// namespace: UnityEngine.Rendering.Universal
// kind: enum
// source: dump.cs lines 343158-343179

public enum RenderPassEvent // TypeDefIndex: 5802
{
	// Fields
	public int value__; // 0x0
	public const RenderPassEvent BeforeRendering = 0;
	public const RenderPassEvent BeforeRenderingShadows = 50;
	public const RenderPassEvent AfterRenderingShadows = 100;
	public const RenderPassEvent BeforeRenderingPrepasses = 150;
	public const RenderPassEvent AfterRenderingPrePasses = 200;
	public const RenderPassEvent BeforeRenderingOpaques = 250;
	public const RenderPassEvent AfterRenderingOpaques = 300;
	public const RenderPassEvent BeforeRenderingSkybox = 350;
	public const RenderPassEvent AfterRenderingSkybox = 400;
	public const RenderPassEvent BeforeRenderingTransparents = 450;
	public const RenderPassEvent AfterRenderingTransparents = 500;
	public const RenderPassEvent BeforeRenderingPostProcessing = 550;
	public const RenderPassEvent AfterRenderingPostProcessing = 600;
	public const RenderPassEvent AfterRendering = 1000;
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFE8C8 Offset: 0xDFE8C8 VA: 0xDFE8C8
