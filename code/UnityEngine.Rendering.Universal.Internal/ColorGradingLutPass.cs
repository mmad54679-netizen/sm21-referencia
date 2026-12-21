// namespace: UnityEngine.Rendering.Universal.Internal
// kind: class
// source: dump.cs lines 344779-344811

public class ColorGradingLutPass : ScriptableRenderPass // TypeDefIndex: 5847
{
	// Fields
	private const string k_ProfilerTag = "Color Grading LUT";
	private readonly Material m_LutBuilderLdr; // 0x68
	private readonly Material m_LutBuilderHdr; // 0x70
	private readonly GraphicsFormat m_HdrLutFormat; // 0x78
	private readonly GraphicsFormat m_LdrLutFormat; // 0x7C
	private RenderTargetHandle m_InternalLut; // 0x80

	// Methods

	// RVA: 0x1BB63C8 Offset: 0x1BB63C8 VA: 0x1BB63C8
	public void .ctor(RenderPassEvent evt, PostProcessData data) { }

	// RVA: 0x1BB8E44 Offset: 0x1BB8E44 VA: 0x1BB8E44
	public void Setup(in RenderTargetHandle internalLut) { }

	// RVA: 0x1BBA524 Offset: 0x1BBA524 VA: 0x1BBA524 Slot: 7
	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData) { }

	// RVA: 0x1BBB304 Offset: 0x1BBB304 VA: 0x1BBB304 Slot: 6
	internal override void OnFinishCameraStackRendering(CommandBuffer cmd) { }

	// RVA: 0x1BBB328 Offset: 0x1BBB328 VA: 0x1BBB328 Slot: 5
	public override void FrameCleanup(CommandBuffer cmd) { }

	[CompilerGeneratedAttribute] // RVA: 0xE01D60 Offset: 0xE01D60 VA: 0xE01D60
	// RVA: 0x1BBA3DC Offset: 0x1BBA3DC VA: 0x1BBA3DC
	private Material <.ctor>g__Load|6_0(Shader shader) { }
}

// Namespace: 
