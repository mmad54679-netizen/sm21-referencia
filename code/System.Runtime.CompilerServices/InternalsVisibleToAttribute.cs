// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 96399-96426

public sealed class InternalsVisibleToAttribute : Attribute // TypeDefIndex: 1349
{
	// Fields
	private string _assemblyName; // 0x10
	private bool _allInternalsVisible; // 0x18

	// Properties
	public string AssemblyName { get; }
	public bool AllInternalsVisible { get; set; }

	// Methods

	// RVA: 0x19F3960 Offset: 0x19F3960 VA: 0x19F3960
	public void .ctor(string assemblyName) { }

	// RVA: 0x19F3994 Offset: 0x19F3994 VA: 0x19F3994
	public string get_AssemblyName() { }

	// RVA: 0x19F399C Offset: 0x19F399C VA: 0x19F399C
	public bool get_AllInternalsVisible() { }

	// RVA: 0x19F39A4 Offset: 0x19F39A4 VA: 0x19F39A4
	public void set_AllInternalsVisible(bool value) { }
}

// Namespace: System.Runtime.CompilerServices
[FriendAccessAllowedAttribute] // RVA: 0xD92824 Offset: 0xD92824 VA: 0xD92824
[AttributeUsageAttribute] // RVA: 0xD92824 Offset: 0xD92824 VA: 0xD92824
