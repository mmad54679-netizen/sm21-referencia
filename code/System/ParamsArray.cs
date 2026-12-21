// namespace: System
// kind: struct
// source: dump.cs lines 50414-50458

internal struct ParamsArray // TypeDefIndex: 286
{
	// Fields
	private static readonly object[] oneArgArray; // 0x0
	private static readonly object[] twoArgArray; // 0x8
	private static readonly object[] threeArgArray; // 0x10
	private readonly object arg0; // 0x0
	private readonly object arg1; // 0x8
	private readonly object arg2; // 0x10
	private readonly object[] args; // 0x18

	// Properties
	public int Length { get; }
	public object Item { get; }

	// Methods

	// RVA: 0xF4AB28 Offset: 0xF4AB28 VA: 0xF4AB28
	public void .ctor(object arg0) { }

	// RVA: 0xF4AB30 Offset: 0xF4AB30 VA: 0xF4AB30
	public void .ctor(object arg0, object arg1) { }

	// RVA: 0xF4AB38 Offset: 0xF4AB38 VA: 0xF4AB38
	public void .ctor(object arg0, object arg1, object arg2) { }

	// RVA: 0xF4AB40 Offset: 0xF4AB40 VA: 0xF4AB40
	public void .ctor(object[] args) { }

	// RVA: 0xF4AB48 Offset: 0xF4AB48 VA: 0xF4AB48
	public int get_Length() { }

	// RVA: 0xF4AB64 Offset: 0xF4AB64 VA: 0xF4AB64
	public object get_Item(int index) { }

	// RVA: 0xF4AB78 Offset: 0xF4AB78 VA: 0xF4AB78
	private object GetAtSlow(int index) { }

	// RVA: 0x1FE60FC Offset: 0x1FE60FC VA: 0x1FE60FC
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E0F0 Offset: 0xD8E0F0 VA: 0xD8E0F0
[Serializable]
