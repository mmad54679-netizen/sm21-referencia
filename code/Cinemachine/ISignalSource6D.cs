// namespace: Cinemachine
// kind: interface
// source: dump.cs lines 360184-360199

public interface ISignalSource6D // TypeDefIndex: 6257
{
	// Properties
	public abstract float SignalDuration { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract float get_SignalDuration();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void GetSignal(float timeSinceSignalStart, out Vector3 pos, out Quaternion rot);
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06424 Offset: 0xE06424 VA: 0xE06424
