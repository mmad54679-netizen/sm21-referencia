// namespace: (global)
// kind: class
// source: dump.cs lines 312411-312468

public class DebugUI.EnumField : DebugUI.Field<int> // TypeDefIndex: 5093
{
	// Fields
	public GUIContent[] enumNames; // 0x50
	public int[] enumValues; // 0x58
	internal int[] quickSeparators; // 0x60
	internal int[] indexes; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xDF574C Offset: 0xDF574C VA: 0xDF574C
	private Func<int> <getIndex>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xDF575C Offset: 0xDF575C VA: 0xDF575C
	private Action<int> <setIndex>k__BackingField; // 0x78

	// Properties
	public Func<int> getIndex { get; set; }
	public Action<int> setIndex { get; set; }
	public int currentIndex { get; set; }
	public Type autoEnum { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF7360 Offset: 0xDF7360 VA: 0xDF7360
	// RVA: 0x1DB4E18 Offset: 0x1DB4E18 VA: 0x1DB4E18
	public Func<int> get_getIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7370 Offset: 0xDF7370 VA: 0xDF7370
	// RVA: 0x1DB4E20 Offset: 0x1DB4E20 VA: 0x1DB4E20
	public void set_getIndex(Func<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7380 Offset: 0xDF7380 VA: 0xDF7380
	// RVA: 0x1DB4E28 Offset: 0x1DB4E28 VA: 0x1DB4E28
	public Action<int> get_setIndex() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF7390 Offset: 0xDF7390 VA: 0xDF7390
	// RVA: 0x1DB4E30 Offset: 0x1DB4E30 VA: 0x1DB4E30
	public void set_setIndex(Action<int> value) { }

	// RVA: 0x1DB4E38 Offset: 0x1DB4E38 VA: 0x1DB4E38
	public int get_currentIndex() { }

	// RVA: 0x1DB4E90 Offset: 0x1DB4E90 VA: 0x1DB4E90
	public void set_currentIndex(int value) { }

	// RVA: 0x1DB4EF8 Offset: 0x1DB4EF8 VA: 0x1DB4EF8
	public void set_autoEnum(Type value) { }

	// RVA: 0x1DB51F4 Offset: 0x1DB51F4 VA: 0x1DB51F4
	internal void InitQuickSeparators() { }

	// RVA: 0x1DB5144 Offset: 0x1DB5144 VA: 0x1DB5144
	internal void InitIndexes() { }

	// RVA: 0x1DB53D0 Offset: 0x1DB53D0 VA: 0x1DB53D0
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF518C Offset: 0xDF518C VA: 0xDF518C
[Serializable]
