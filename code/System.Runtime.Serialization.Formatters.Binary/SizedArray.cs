// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 90306-90341

internal sealed class SizedArray : ICloneable // TypeDefIndex: 1160
{
	// Fields
	internal object[] objects; // 0x10
	internal object[] negObjects; // 0x18

	// Properties
	internal object Item { get; set; }

	// Methods

	// RVA: 0x1D7C94C Offset: 0x1D7C94C VA: 0x1D7C94C
	internal void .ctor() { }

	// RVA: 0x1D7C9C0 Offset: 0x1D7C9C0 VA: 0x1D7C9C0
	internal void .ctor(int length) { }

	// RVA: 0x1D7CA40 Offset: 0x1D7CA40 VA: 0x1D7CA40
	private void .ctor(SizedArray sizedArray) { }

	// RVA: 0x1D7CB04 Offset: 0x1D7CB04 VA: 0x1D7CB04 Slot: 4
	public object Clone() { }

	// RVA: 0x1D72C94 Offset: 0x1D72C94 VA: 0x1D72C94
	internal object get_Item(int index) { }

	// RVA: 0x1D7CB64 Offset: 0x1D7CB64 VA: 0x1D7CB64
	internal void set_Item(int index, object value) { }

	// RVA: 0x1D7CC78 Offset: 0x1D7CC78 VA: 0x1D7CC78
	internal void IncreaseCapacity(int index) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
[DefaultMemberAttribute] // RVA: 0xD91BB8 Offset: 0xD91BB8 VA: 0xD91BB8
[Serializable]
