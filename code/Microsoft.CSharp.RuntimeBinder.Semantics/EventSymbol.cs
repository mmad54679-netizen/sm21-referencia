// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 371379-371408

internal sealed class EventSymbol : Symbol // TypeDefIndex: 6595
{
	// Fields
	public EventInfo AssociatedEventInfo; // 0x38
	public bool isStatic; // 0x40
	public bool isOverride; // 0x41
	public CType type; // 0x48
	public MethodSymbol methAdd; // 0x50
	public MethodSymbol methRemove; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE11204 Offset: 0xE11204 VA: 0xE11204
	private bool <IsWindowsRuntimeEvent>k__BackingField; // 0x60

	// Properties
	public bool IsWindowsRuntimeEvent { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE11B48 Offset: 0xE11B48 VA: 0xE11B48
	// RVA: 0x1CC8A60 Offset: 0x1CC8A60 VA: 0x1CC8A60
	public bool get_IsWindowsRuntimeEvent() { }

	[CompilerGeneratedAttribute] // RVA: 0xE11B58 Offset: 0xE11B58 VA: 0xE11B58
	// RVA: 0x1CC8A68 Offset: 0x1CC8A68 VA: 0x1CC8A68
	public void set_IsWindowsRuntimeEvent(bool value) { }

	// RVA: 0x1CC8A74 Offset: 0x1CC8A74 VA: 0x1CC8A74
	public void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
