// namespace: System.Security
// kind: class
// source: dump.cs lines 81558-81599

public sealed class NamedPermissionSet : PermissionSet // TypeDefIndex: 914
{
	// Fields
	private string name; // 0x30
	private string description; // 0x38

	// Properties
	public string Name { get; set; }

	// Methods

	// RVA: 0x2074AD4 Offset: 0x2074AD4 VA: 0x2074AD4
	internal void .ctor() { }

	// RVA: 0x2074BA4 Offset: 0x2074BA4 VA: 0x2074BA4
	public void .ctor(string name, PermissionState state) { }

	// RVA: 0x2074D34 Offset: 0x2074D34 VA: 0x2074D34
	public void .ctor(string name) { }

	// RVA: 0x2074D3C Offset: 0x2074D3C VA: 0x2074D3C
	public string get_Name() { }

	// RVA: 0x2074C70 Offset: 0x2074C70 VA: 0x2074C70
	public void set_Name(string value) { }

	// RVA: 0x2074D44 Offset: 0x2074D44 VA: 0x2074D44 Slot: 12
	public override SecurityElement ToXml() { }

	[ComVisibleAttribute] // RVA: 0xD9A5DC Offset: 0xD9A5DC VA: 0xD9A5DC
	// RVA: 0x20752E0 Offset: 0x20752E0 VA: 0x20752E0 Slot: 0
	public override bool Equals(object obj) { }

	[ComVisibleAttribute] // RVA: 0xD9A5F0 Offset: 0xD9A5F0 VA: 0xD9A5F0
	// RVA: 0x207552C Offset: 0x207552C VA: 0x207552C Slot: 2
	public override int GetHashCode() { }
}

// Namespace: System.Security
[MonoTODOAttribute] // RVA: 0xD90CFC Offset: 0xD90CFC VA: 0xD90CFC
[ComVisibleAttribute] // RVA: 0xD90CFC Offset: 0xD90CFC VA: 0xD90CFC
[Serializable]
