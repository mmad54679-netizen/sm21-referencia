// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276451-276505

internal class PersistentCall // TypeDefIndex: 4064
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xDB38F8 Offset: 0xDB38F8 VA: 0xDB38F8
	[SerializeField] // RVA: 0xDB38F8 Offset: 0xDB38F8 VA: 0xDB38F8
	private Object m_Target; // 0x10
	[FormerlySerializedAsAttribute] // RVA: 0xDB3944 Offset: 0xDB3944 VA: 0xDB3944
	[SerializeField] // RVA: 0xDB3944 Offset: 0xDB3944 VA: 0xDB3944
	private string m_MethodName; // 0x18
	[SerializeField] // RVA: 0xDB3990 Offset: 0xDB3990 VA: 0xDB3990
	[FormerlySerializedAsAttribute] // RVA: 0xDB3990 Offset: 0xDB3990 VA: 0xDB3990
	private PersistentListenerMode m_Mode; // 0x20
	[SerializeField] // RVA: 0xDB39DC Offset: 0xDB39DC VA: 0xDB39DC
	[FormerlySerializedAsAttribute] // RVA: 0xDB39DC Offset: 0xDB39DC VA: 0xDB39DC
	private ArgumentCache m_Arguments; // 0x28
	[FormerlySerializedAsAttribute] // RVA: 0xDB3A28 Offset: 0xDB3A28 VA: 0xDB3A28
	[FormerlySerializedAsAttribute] // RVA: 0xDB3A28 Offset: 0xDB3A28 VA: 0xDB3A28
	[SerializeField] // RVA: 0xDB3A28 Offset: 0xDB3A28 VA: 0xDB3A28
	private UnityEventCallState m_CallState; // 0x30

	// Properties
	public Object target { get; }
	public string methodName { get; }
	public PersistentListenerMode mode { get; }
	public ArgumentCache arguments { get; }

	// Methods

	// RVA: 0x2312DCC Offset: 0x2312DCC VA: 0x2312DCC
	public Object get_target() { }

	// RVA: 0x2312DD4 Offset: 0x2312DD4 VA: 0x2312DD4
	public string get_methodName() { }

	// RVA: 0x2312DDC Offset: 0x2312DDC VA: 0x2312DDC
	public PersistentListenerMode get_mode() { }

	// RVA: 0x2312DE4 Offset: 0x2312DE4 VA: 0x2312DE4
	public ArgumentCache get_arguments() { }

	// RVA: 0x2312DEC Offset: 0x2312DEC VA: 0x2312DEC
	public bool IsValid() { }

	// RVA: 0x2312E80 Offset: 0x2312E80 VA: 0x2312E80
	public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent) { }

	// RVA: 0x23131F0 Offset: 0x23131F0 VA: 0x23131F0
	private static BaseInvokableCall GetObjectCall(Object target, MethodInfo method, ArgumentCache arguments) { }

	// RVA: 0x23135FC Offset: 0x23135FC VA: 0x23135FC
	public void .ctor() { }
}

// Namespace: UnityEngine.Events
[Serializable]
