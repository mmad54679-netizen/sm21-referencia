// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 280168-280216

public abstract class RenderPipeline // TypeDefIndex: 4282
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB406C Offset: 0xDB406C VA: 0xDB406C
	[DebuggerBrowsableAttribute] // RVA: 0xDB406C Offset: 0xDB406C VA: 0xDB406C
	private bool <disposed>k__BackingField; // 0x10

	// Properties
	public bool disposed { get; set; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void Render(ScriptableRenderContext context, Camera[] cameras);

	// RVA: 0x22FAC50 Offset: 0x22FAC50 VA: 0x22FAC50
	protected static void BeginFrameRendering(ScriptableRenderContext context, Camera[] cameras) { }

	// RVA: 0x22FAD64 Offset: 0x22FAD64 VA: 0x22FAD64
	protected static void BeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x22FAE78 Offset: 0x22FAE78 VA: 0x22FAE78
	protected static void EndFrameRendering(ScriptableRenderContext context, Camera[] cameras) { }

	// RVA: 0x22FAF8C Offset: 0x22FAF8C VA: 0x22FAF8C
	protected static void EndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x22FB0A0 Offset: 0x22FB0A0 VA: 0x22FB0A0
	internal void InternalRender(ScriptableRenderContext context, Camera[] cameras) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB428 Offset: 0xDBB428 VA: 0xDBB428
	// RVA: 0x22FB160 Offset: 0x22FB160 VA: 0x22FB160
	public bool get_disposed() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB438 Offset: 0xDBB438 VA: 0xDBB438
	// RVA: 0x22FB168 Offset: 0x22FB168 VA: 0x22FB168
	private void set_disposed(bool value) { }

	// RVA: 0x22FB174 Offset: 0x22FB174 VA: 0x22FB174
	internal void Dispose() { }

	// RVA: 0x22FB1FC Offset: 0x22FB1FC VA: 0x22FB1FC Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x22FB200 Offset: 0x22FB200 VA: 0x22FB200
	protected void .ctor() { }
}

// Namespace: UnityEngine.Rendering
