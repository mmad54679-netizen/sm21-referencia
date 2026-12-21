// namespace: (global)
// kind: struct
// source: dump.cs lines 357472-357496

private struct CinemachineComposer.FovCache // TypeDefIndex: 6187
{
	// Fields
	public Rect mFovSoftGuideRect; // 0x0
	public Rect mFovHardGuideRect; // 0x10
	public float mFovH; // 0x20
	public float mFov; // 0x24
	private float mOrthoSizeOverDistance; // 0x28
	private float mAspect; // 0x2C
	private Rect mSoftGuideRect; // 0x30
	private Rect mHardGuideRect; // 0x40

	// Methods

	// RVA: 0xF53720 Offset: 0xF53720 VA: 0xF53720
	public void UpdateCache(LensSettings lens, Rect softGuide, Rect hardGuide, float targetDistance) { }

	// RVA: 0xF5375C Offset: 0xF5375C VA: 0xF5375C
	private Rect ScreenToFOV(Rect rScreen, float fov, float fovH, float aspect) { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06000 Offset: 0xE06000 VA: 0xE06000
[AddComponentMenu] // RVA: 0xE06000 Offset: 0xE06000 VA: 0xE06000
[SaveDuringPlayAttribute] // RVA: 0xE06000 Offset: 0xE06000 VA: 0xE06000
