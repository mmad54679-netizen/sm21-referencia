// namespace: (global)
// kind: class
// source: dump.cs lines 360258-360293

private class UpdateTracker.UpdateStatus // TypeDefIndex: 6261
{
	// Fields
	private const int kWindowSize = 30;
	private int windowStart; // 0x10
	private int numWindowLateUpdateMoves; // 0x14
	private int numWindowFixedUpdateMoves; // 0x18
	private int numWindows; // 0x1C
	private int lastFrameUpdated; // 0x20
	private Matrix4x4 lastPos; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xE0C3F4 Offset: 0xE0C3F4 VA: 0xE0C3F4
	private UpdateTracker.UpdateClock <PreferredUpdate>k__BackingField; // 0x64

	// Properties
	public UpdateTracker.UpdateClock PreferredUpdate { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE0D1F8 Offset: 0xE0D1F8 VA: 0xE0D1F8
	// RVA: 0x27F3E38 Offset: 0x27F3E38 VA: 0x27F3E38
	public UpdateTracker.UpdateClock get_PreferredUpdate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D208 Offset: 0xE0D208 VA: 0xE0D208
	// RVA: 0x27F3E40 Offset: 0x27F3E40 VA: 0x27F3E40
	private void set_PreferredUpdate(UpdateTracker.UpdateClock value) { }

	// RVA: 0x27F3C68 Offset: 0x27F3C68 VA: 0x27F3C68
	public void .ctor(int currentFrame, Matrix4x4 pos) { }

	// RVA: 0x27F3920 Offset: 0x27F3920 VA: 0x27F3920
	public void OnUpdate(int currentFrame, UpdateTracker.UpdateClock currentClock, Matrix4x4 pos) { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE0644C Offset: 0xE0644C VA: 0xE0644C
[SaveDuringPlayAttribute] // RVA: 0xE0644C Offset: 0xE0644C VA: 0xE0644C
