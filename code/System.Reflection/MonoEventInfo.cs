// namespace: System.Reflection
// kind: struct
// source: dump.cs lines 64026-64047

internal struct MonoEventInfo // TypeDefIndex: 571
{
	// Fields
	public Type declaring_type; // 0x0
	public Type reflected_type; // 0x8
	public string name; // 0x10
	public MethodInfo add_method; // 0x18
	public MethodInfo remove_method; // 0x20
	public MethodInfo raise_method; // 0x28
	public EventAttributes attrs; // 0x30
	public MethodInfo[] other_methods; // 0x38

	// Methods

	// RVA: 0x23DF94C Offset: 0x23DF94C VA: 0x23DF94C
	private static void get_event_info(MonoEvent ev, out MonoEventInfo info) { }

	// RVA: 0x23DF548 Offset: 0x23DF548 VA: 0x23DF548
	internal static MonoEventInfo GetEventInfo(MonoEvent ev) { }
}

// Namespace: System.Reflection
