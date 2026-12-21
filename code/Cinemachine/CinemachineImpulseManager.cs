// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360643-360694

public class CinemachineImpulseManager // TypeDefIndex: 6276
{
	// Fields
	private static CinemachineImpulseManager sInstance; // 0x0
	private const float Epsilon = 0.0001;
	private List<CinemachineImpulseManager.ImpulseEvent> m_ExpiredEvents; // 0x10
	private List<CinemachineImpulseManager.ImpulseEvent> m_ActiveEvents; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE0B884 Offset: 0xE0B884 VA: 0xE0B884
	private bool <IgnoreTimeScale>k__BackingField; // 0x20

	// Properties
	public static CinemachineImpulseManager Instance { get; }
	public bool IgnoreTimeScale { get; set; }
	private float CurrentTime { get; }

	// Methods

	// RVA: 0x1E93074 Offset: 0x1E93074 VA: 0x1E93074
	private void .ctor() { }

	// RVA: 0x1E92510 Offset: 0x1E92510 VA: 0x1E92510
	public static CinemachineImpulseManager get_Instance() { }

	// RVA: 0x1E92CE4 Offset: 0x1E92CE4 VA: 0x1E92CE4
	public bool GetImpulseAt(Vector3 listenerLocation, bool distance2D, int channelMask, out Vector3 pos, out Quaternion rot) { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D0C8 Offset: 0xE0D0C8 VA: 0xE0D0C8
	// RVA: 0x1E93734 Offset: 0x1E93734 VA: 0x1E93734
	public bool get_IgnoreTimeScale() { }

	[CompilerGeneratedAttribute] // RVA: 0xE0D0D8 Offset: 0xE0D0D8 VA: 0xE0D0D8
	// RVA: 0x1E9373C Offset: 0x1E9373C VA: 0x1E9373C
	public void set_IgnoreTimeScale(bool value) { }

	// RVA: 0x1E93748 Offset: 0x1E93748 VA: 0x1E93748
	private float get_CurrentTime() { }

	// RVA: 0x1E925D4 Offset: 0x1E925D4 VA: 0x1E925D4
	public CinemachineImpulseManager.ImpulseEvent NewImpulseEvent() { }

	// RVA: 0x1E92700 Offset: 0x1E92700 VA: 0x1E92700
	public void AddImpulseEvent(CinemachineImpulseManager.ImpulseEvent e) { }

	// RVA: 0x1E93768 Offset: 0x1E93768 VA: 0x1E93768
	public void Clear() { }

	// RVA: 0x1E9381C Offset: 0x1E9381C VA: 0x1E9381C
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
