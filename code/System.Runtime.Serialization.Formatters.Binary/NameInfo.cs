// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 90435-90474

internal sealed class NameInfo // TypeDefIndex: 1165
{
	// Fields
	internal string NIFullName; // 0x10
	internal long NIobjectId; // 0x18
	internal long NIassemId; // 0x20
	internal InternalPrimitiveTypeE NIprimitiveTypeEnum; // 0x28
	internal Type NItype; // 0x30
	internal bool NIisSealed; // 0x38
	internal bool NIisArray; // 0x39
	internal bool NIisArrayItem; // 0x3A
	internal bool NItransmitTypeOnObject; // 0x3B
	internal bool NItransmitTypeOnMember; // 0x3C
	internal bool NIisParentTypeOnObject; // 0x3D
	internal InternalArrayTypeE NIarrayEnum; // 0x40
	private bool NIsealedStatusChecked; // 0x44

	// Properties
	public bool IsSealed { get; }
	public string NIname { get; set; }

	// Methods

	// RVA: 0x1D72054 Offset: 0x1D72054 VA: 0x1D72054
	internal void .ctor() { }

	// RVA: 0x1D7205C Offset: 0x1D7205C VA: 0x1D7205C
	internal void Init() { }

	// RVA: 0x1D7207C Offset: 0x1D7207C VA: 0x1D7207C
	public bool get_IsSealed() { }

	// RVA: 0x1D720D4 Offset: 0x1D720D4 VA: 0x1D720D4
	public string get_NIname() { }

	// RVA: 0x1D72118 Offset: 0x1D72118 VA: 0x1D72118
	public void set_NIname(string value) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
