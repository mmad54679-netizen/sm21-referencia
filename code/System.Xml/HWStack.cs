// namespace: System.Xml
// kind: class
// source: dump.cs lines 187698-187747

internal class HWStack : ICloneable // TypeDefIndex: 1967
{
	// Fields
	private object[] stack; // 0x10
	private int growthRate; // 0x18
	private int used; // 0x1C
	private int size; // 0x20
	private int limit; // 0x24

	// Properties
	internal object Item { get; set; }
	internal int Length { get; }

	// Methods

	// RVA: 0x1F05A34 Offset: 0x1F05A34 VA: 0x1F05A34
	internal void .ctor(int GrowthRate) { }

	// RVA: 0x1F05A3C Offset: 0x1F05A3C VA: 0x1F05A3C
	internal void .ctor(int GrowthRate, int limit) { }

	// RVA: 0x1F05AB8 Offset: 0x1F05AB8 VA: 0x1F05AB8
	internal object Push() { }

	// RVA: 0x1F05BF4 Offset: 0x1F05BF4 VA: 0x1F05BF4
	internal object Pop() { }

	// RVA: 0x1F05C48 Offset: 0x1F05C48 VA: 0x1F05C48
	internal object Peek() { }

	// RVA: 0x1F05C98 Offset: 0x1F05C98 VA: 0x1F05C98
	internal void AddToTop(object o) { }

	// RVA: 0x1F05D18 Offset: 0x1F05D18 VA: 0x1F05D18
	internal object get_Item(int index) { }

	// RVA: 0x1F05DD0 Offset: 0x1F05DD0 VA: 0x1F05DD0
	internal void set_Item(int index, object value) { }

	// RVA: 0x1F05EB0 Offset: 0x1F05EB0 VA: 0x1F05EB0
	internal int get_Length() { }

	// RVA: 0x1F05EB8 Offset: 0x1F05EB8 VA: 0x1F05EB8
	private void .ctor(object[] stack, int growthRate, int used, int size) { }

	// RVA: 0x1F05F08 Offset: 0x1F05F08 VA: 0x1F05F08 Slot: 4
	public object Clone() { }
}

// Namespace: System.Xml
