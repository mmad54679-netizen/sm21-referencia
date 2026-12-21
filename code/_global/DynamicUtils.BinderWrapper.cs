// namespace: (global)
// kind: class
// source: dump.cs lines 380198-380231

internal static class DynamicUtils.BinderWrapper // TypeDefIndex: 6815
{
	// Fields
	[NullableAttribute] // RVA: 0xE16674 Offset: 0xE16674 VA: 0xE16674
	private static object _getCSharpArgumentInfoArray; // 0x0
	[NullableAttribute] // RVA: 0xE16688 Offset: 0xE16688 VA: 0xE16688
	private static object _setCSharpArgumentInfoArray; // 0x8
	[NullableAttribute] // RVA: 0xE1669C Offset: 0xE1669C VA: 0xE1669C
	private static MethodCall<object, object> _getMemberCall; // 0x10
	[NullableAttribute] // RVA: 0xE166B0 Offset: 0xE166B0 VA: 0xE166B0
	private static MethodCall<object, object> _setMemberCall; // 0x18
	private static bool _init; // 0x20

	// Methods

	// RVA: 0x2012F4C Offset: 0x2012F4C VA: 0x2012F4C
	private static void Init() { }

	// RVA: 0x2013110 Offset: 0x2013110 VA: 0x2013110
	private static object CreateSharpArgumentInfoArray(int[] values) { }

	// RVA: 0x20133C0 Offset: 0x20133C0 VA: 0x20133C0
	private static void CreateMemberCalls() { }

	// RVA: 0x201385C Offset: 0x201385C VA: 0x201385C
	public static CallSiteBinder GetMember(string name, Type context) { }

	// RVA: 0x2013A28 Offset: 0x2013A28 VA: 0x2013A28
	public static CallSiteBinder SetMember(string name, Type context) { }
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE1368C Offset: 0xE1368C VA: 0xE1368C
[NullableAttribute] // RVA: 0xE1368C Offset: 0xE1368C VA: 0xE1368C
