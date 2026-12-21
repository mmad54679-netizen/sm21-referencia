// namespace: (global)
// kind: class
// source: dump.cs lines 355481-355508

private class CinemachineBrain.BrainFrame // TypeDefIndex: 6141
{
	// Fields
	public int id; // 0x10
	public CinemachineBlend blend; // 0x18
	public CinemachineBlend workingBlend; // 0x20
	public BlendSourceVirtualCamera workingBlendSource; // 0x28
	public float deltaTimeOverride; // 0x30
	public float timeOfOverride; // 0x34

	// Properties
	public bool Active { get; }
	public bool TimeOverrideExpired { get; }

	// Methods

	// RVA: 0x2284B80 Offset: 0x2284B80 VA: 0x2284B80
	public bool get_Active() { }

	// RVA: 0x2284B98 Offset: 0x2284B98 VA: 0x2284B98
	public bool get_TimeOverrideExpired() { }

	// RVA: 0x228327C Offset: 0x228327C VA: 0x228327C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE066BC Offset: 0xE066BC VA: 0xE066BC
