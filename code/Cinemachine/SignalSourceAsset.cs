// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360200-360218

public abstract class SignalSourceAsset : ScriptableObject, ISignalSource6D // TypeDefIndex: 6258
{
	// Properties
	public abstract float SignalDuration { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public abstract float get_SignalDuration();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void GetSignal(float timeSinceSignalStart, out Vector3 pos, out Quaternion rot);

	// RVA: 0x27F24D4 Offset: 0x27F24D4 VA: 0x27F24D4
	protected void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06438 Offset: 0xE06438 VA: 0xE06438
