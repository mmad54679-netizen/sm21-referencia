// namespace: (global)
// kind: class
// source: dump.cs lines 258600-258644

private class ExpandoObject.ExpandoData // TypeDefIndex: 3713
{
	// Fields
	internal static ExpandoObject.ExpandoData Empty; // 0x0
	internal readonly ExpandoClass Class; // 0x10
	private readonly object[] _dataArray; // 0x18
	private int _version; // 0x20

	// Properties
	internal object Item { get; set; }
	internal int Version { get; }
	internal int Length { get; }

	// Methods

	// RVA: 0x22B44D8 Offset: 0x22B44D8 VA: 0x22B44D8
	internal object get_Item(int index) { }

	// RVA: 0x22B48EC Offset: 0x22B48EC VA: 0x22B48EC
	internal void set_Item(int index, object value) { }

	// RVA: 0x22B62DC Offset: 0x22B62DC VA: 0x22B62DC
	internal int get_Version() { }

	// RVA: 0x22B4C5C Offset: 0x22B4C5C VA: 0x22B4C5C
	internal int get_Length() { }

	// RVA: 0x22B62E4 Offset: 0x22B62E4 VA: 0x22B62E4
	private void .ctor() { }

	// RVA: 0x22B63F8 Offset: 0x22B63F8 VA: 0x22B63F8
	internal void .ctor(ExpandoClass klass, object[] data, int version) { }

	// RVA: 0x22B4C94 Offset: 0x22B4C94 VA: 0x22B4C94
	internal ExpandoObject.ExpandoData UpdateClass(ExpandoClass newClass) { }

	// RVA: 0x22B6438 Offset: 0x22B6438 VA: 0x22B6438
	private static int GetAlignedSize(int len) { }

	// RVA: 0x22B6444 Offset: 0x22B6444 VA: 0x22B6444
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA645C Offset: 0xDA645C VA: 0xDA645C
