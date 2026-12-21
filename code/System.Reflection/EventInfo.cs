// namespace: System.Reflection
// kind: class
// source: dump.cs lines 63634-63706

public abstract class EventInfo : MemberInfo, _EventInfo // TypeDefIndex: 562
{
	// Fields
	private EventInfo.AddEventAdapter cached_add_event; // 0x10

	// Properties
	public virtual Type EventHandlerType { get; }
	public override MemberTypes MemberType { get; }
	public virtual MethodInfo AddMethod { get; }
	public virtual MethodInfo RemoveMethod { get; }

	// Methods

	// RVA: 0x23DA0C4 Offset: 0x23DA0C4 VA: 0x23DA0C4 Slot: 17
	public virtual Type get_EventHandlerType() { }

	// RVA: 0x23DA138 Offset: 0x23DA138 VA: 0x23DA138 Slot: 7
	public override MemberTypes get_MemberType() { }

	// RVA: 0x23DA140 Offset: 0x23DA140 VA: 0x23DA140
	protected void .ctor() { }

	[DebuggerStepThroughAttribute] // RVA: 0xD994AC Offset: 0xD994AC VA: 0xD994AC
	[DebuggerHiddenAttribute] // RVA: 0xD994AC Offset: 0xD994AC VA: 0xD994AC
	// RVA: 0x23DA150 Offset: 0x23DA150 VA: 0x23DA150 Slot: 18
	public virtual void AddEventHandler(object target, Delegate handler) { }

	// RVA: 0x23DA2E4 Offset: 0x23DA2E4 VA: 0x23DA2E4 Slot: 19
	public MethodInfo GetAddMethod() { }

	// RVA: -1 Offset: -1 Slot: 20
	public abstract MethodInfo GetAddMethod(bool nonPublic);

	// RVA: -1 Offset: -1 Slot: 21
	public abstract MethodInfo GetRaiseMethod(bool nonPublic);

	// RVA: 0x23DA450 Offset: 0x23DA450 VA: 0x23DA450 Slot: 22
	public MethodInfo GetRemoveMethod() { }

	// RVA: -1 Offset: -1 Slot: 23
	public abstract MethodInfo GetRemoveMethod(bool nonPublic);

	[DebuggerHiddenAttribute] // RVA: 0xD994E4 Offset: 0xD994E4 VA: 0xD994E4
	[DebuggerStepThroughAttribute] // RVA: 0xD994E4 Offset: 0xD994E4 VA: 0xD994E4
	// RVA: 0x23DA464 Offset: 0x23DA464 VA: 0x23DA464 Slot: 24
	public virtual void RemoveEventHandler(object target, Delegate handler) { }

	// RVA: 0x23DA5B4 Offset: 0x23DA5B4 VA: 0x23DA5B4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x23DA5C0 Offset: 0x23DA5C0 VA: 0x23DA5C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x23DA5D0 Offset: 0x23DA5D0 VA: 0x23DA5D0
	public static bool op_Equality(EventInfo left, EventInfo right) { }

	// RVA: 0x23DA61C Offset: 0x23DA61C VA: 0x23DA61C
	public static bool op_Inequality(EventInfo left, EventInfo right) { }

	// RVA: 0x23DA678 Offset: 0x23DA678 VA: 0x23DA678 Slot: 25
	public virtual MethodInfo get_AddMethod() { }

	// RVA: 0x23DA68C Offset: 0x23DA68C VA: 0x23DA68C Slot: 26
	public virtual MethodInfo get_RemoveMethod() { }

	// RVA: 0x23DA6A0 Offset: 0x23DA6A0 VA: 0x23DA6A0
	private static EventInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle) { }

	// RVA: 0x23DA6A4 Offset: 0x23DA6A4 VA: 0x23DA6A4
	internal static EventInfo GetEventFromHandle(RuntimeEventHandle handle, RuntimeTypeHandle reflectedType) { }
}

// Namespace: 
