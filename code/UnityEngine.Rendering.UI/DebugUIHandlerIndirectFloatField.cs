// namespace: UnityEngine.Rendering.UI
// kind: class
// source: dump.cs lines 317481-317519

public class DebugUIHandlerIndirectFloatField : DebugUIHandlerWidget // TypeDefIndex: 5230
{
	// Fields
	public Text nameLabel; // 0x58
	public Text valueLabel; // 0x60
	public Func<float> getter; // 0x68
	public Action<float> setter; // 0x70
	public Func<float> incStepGetter; // 0x78
	public Func<float> incStepMultGetter; // 0x80
	public Func<float> decimalsGetter; // 0x88

	// Methods

	// RVA: 0x1DC289C Offset: 0x1DC289C VA: 0x1DC289C
	public void Init() { }

	// RVA: 0x1DC4C48 Offset: 0x1DC4C48 VA: 0x1DC4C48 Slot: 6
	public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	// RVA: 0x1DC4CAC Offset: 0x1DC4CAC VA: 0x1DC4CAC Slot: 7
	public override void OnDeselection() { }

	// RVA: 0x1DC4D08 Offset: 0x1DC4D08 VA: 0x1DC4D08 Slot: 9
	public override void OnIncrement(bool fast) { }

	// RVA: 0x1DC4DEC Offset: 0x1DC4DEC VA: 0x1DC4DEC Slot: 10
	public override void OnDecrement(bool fast) { }

	// RVA: 0x1DC4D14 Offset: 0x1DC4D14 VA: 0x1DC4D14
	private void ChangeValue(bool fast, float multiplier) { }

	// RVA: 0x1DC4B30 Offset: 0x1DC4B30 VA: 0x1DC4B30
	private void UpdateValueLabel() { }

	// RVA: 0x1DC4DF8 Offset: 0x1DC4DF8 VA: 0x1DC4DF8
	public void .ctor() { }
}

// Namespace: UnityEngine.Rendering.UI
