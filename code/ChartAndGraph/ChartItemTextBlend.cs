// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576847-576888

internal class ChartItemTextBlend : ChartItemLerpEffect // TypeDefIndex: 11652
{
	// Fields
	private Text mText; // 0x60
	private Shadow[] mShadows; // 0x68
	private Dictionary<Object, float> mInitialValues; // 0x70
	private CanvasRenderer mRenderer; // 0x78

	// Properties
	internal override Quaternion Rotation { get; }
	internal override Vector3 ScaleMultiplier { get; }
	internal override Vector3 Translation { get; }

	// Methods

	// RVA: 0x1D61814 Offset: 0x1D61814 VA: 0x1D61814 Slot: 6
	protected override void Start() { }

	// RVA: 0x1D61920 Offset: 0x1D61920 VA: 0x1D61920 Slot: 11
	internal override Quaternion get_Rotation() { }

	// RVA: 0x1D61980 Offset: 0x1D61980 VA: 0x1D61980 Slot: 10
	internal override Vector3 get_ScaleMultiplier() { }

	// RVA: 0x1D619C0 Offset: 0x1D619C0 VA: 0x1D619C0 Slot: 12
	internal override Vector3 get_Translation() { }

	// RVA: 0x1D61A20 Offset: 0x1D61A20 VA: 0x1D61A20 Slot: 14
	protected override float GetStartValue() { }

	// RVA: 0x1D61ABC Offset: 0x1D61ABC VA: 0x1D61ABC
	private CanvasRenderer EnsureRenderer() { }

	// RVA: 0x1D61B54 Offset: 0x1D61B54 VA: 0x1D61B54 Slot: 13
	protected override void ApplyLerp(float value) { }

	// RVA: 0x1D61DBC Offset: 0x1D61DBC VA: 0x1D61DBC
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[Serializable]
