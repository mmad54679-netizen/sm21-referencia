// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 275895-275957

internal class ArgumentCache : ISerializationCallbackReceiver // TypeDefIndex: 4055
{
	// Fields
	[SerializeField] // RVA: 0xDB3640 Offset: 0xDB3640 VA: 0xDB3640
	[FormerlySerializedAsAttribute] // RVA: 0xDB3640 Offset: 0xDB3640 VA: 0xDB3640
	private Object m_ObjectArgument; // 0x10
	[SerializeField] // RVA: 0xDB368C Offset: 0xDB368C VA: 0xDB368C
	[FormerlySerializedAsAttribute] // RVA: 0xDB368C Offset: 0xDB368C VA: 0xDB368C
	private string m_ObjectArgumentAssemblyTypeName; // 0x18
	[FormerlySerializedAsAttribute] // RVA: 0xDB36D8 Offset: 0xDB36D8 VA: 0xDB36D8
	[SerializeField] // RVA: 0xDB36D8 Offset: 0xDB36D8 VA: 0xDB36D8
	private int m_IntArgument; // 0x20
	[SerializeField] // RVA: 0xDB3724 Offset: 0xDB3724 VA: 0xDB3724
	[FormerlySerializedAsAttribute] // RVA: 0xDB3724 Offset: 0xDB3724 VA: 0xDB3724
	private float m_FloatArgument; // 0x24
	[SerializeField] // RVA: 0xDB3770 Offset: 0xDB3770 VA: 0xDB3770
	[FormerlySerializedAsAttribute] // RVA: 0xDB3770 Offset: 0xDB3770 VA: 0xDB3770
	private string m_StringArgument; // 0x28
	[SerializeField] // RVA: 0xDB37BC Offset: 0xDB37BC VA: 0xDB37BC
	private bool m_BoolArgument; // 0x30

	// Properties
	public Object unityObjectArgument { get; }
	public string unityObjectArgumentAssemblyTypeName { get; }
	public int intArgument { get; }
	public float floatArgument { get; }
	public string stringArgument { get; }
	public bool boolArgument { get; }

	// Methods

	// RVA: 0x231225C Offset: 0x231225C VA: 0x231225C
	public Object get_unityObjectArgument() { }

	// RVA: 0x2312264 Offset: 0x2312264 VA: 0x2312264
	public string get_unityObjectArgumentAssemblyTypeName() { }

	// RVA: 0x231226C Offset: 0x231226C VA: 0x231226C
	public int get_intArgument() { }

	// RVA: 0x2312274 Offset: 0x2312274 VA: 0x2312274
	public float get_floatArgument() { }

	// RVA: 0x231227C Offset: 0x231227C VA: 0x231227C
	public string get_stringArgument() { }

	// RVA: 0x2312284 Offset: 0x2312284 VA: 0x2312284
	public bool get_boolArgument() { }

	// RVA: 0x231228C Offset: 0x231228C VA: 0x231228C
	private void TidyAssemblyTypeName() { }

	// RVA: 0x23124A0 Offset: 0x23124A0 VA: 0x23124A0 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x23124A4 Offset: 0x23124A4 VA: 0x23124A4 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x23124A8 Offset: 0x23124A8 VA: 0x23124A8
	public void .ctor() { }
}

// Namespace: UnityEngine.Events
