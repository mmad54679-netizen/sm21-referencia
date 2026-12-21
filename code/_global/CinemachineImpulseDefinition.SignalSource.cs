// namespace: (global)
// kind: class
// source: dump.cs lines 360576-360602

private class CinemachineImpulseDefinition.SignalSource : ISignalSource6D // TypeDefIndex: 6272
{
	// Fields
	private CinemachineImpulseDefinition m_Def; // 0x10
	private Vector3 m_Velocity; // 0x18
	private float m_StartTimeOffset; // 0x24

	// Properties
	public float SignalDuration { get; }

	// Methods

	// RVA: 0x1E92668 Offset: 0x1E92668 VA: 0x1E92668
	public void .ctor(CinemachineImpulseDefinition def, Vector3 velocity) { }

	// RVA: 0x1E92848 Offset: 0x1E92848 VA: 0x1E92848 Slot: 4
	public float get_SignalDuration() { }

	// RVA: 0x1E92874 Offset: 0x1E92874 VA: 0x1E92874 Slot: 5
	public void GetSignal(float timeSinceSignalStart, out Vector3 pos, out Quaternion rot) { }
}

// Namespace: Cinemachine
[SaveDuringPlayAttribute] // RVA: 0xE064EC Offset: 0xE064EC VA: 0xE064EC
[AddComponentMenu] // RVA: 0xE064EC Offset: 0xE064EC VA: 0xE064EC
[DocumentationSortingAttribute] // RVA: 0xE064EC Offset: 0xE064EC VA: 0xE064EC
[ExecuteAlways] // RVA: 0xE064EC Offset: 0xE064EC VA: 0xE064EC
