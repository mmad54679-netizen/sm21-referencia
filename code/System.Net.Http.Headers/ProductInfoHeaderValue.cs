// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336196-336251

public class ProductInfoHeaderValue : ICloneable // TypeDefIndex: 5590
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFABC0 Offset: 0xDFABC0 VA: 0xDFABC0
	private string <Comment>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFABD0 Offset: 0xDFABD0 VA: 0xDFABD0
	private ProductHeaderValue <Product>k__BackingField; // 0x18

	// Properties
	public string Comment { get; set; }
	public ProductHeaderValue Product { get; set; }

	// Methods

	// RVA: 0x1C1677C Offset: 0x1C1677C VA: 0x1C1677C
	public void .ctor(ProductHeaderValue product) { }

	// RVA: 0x1C1680C Offset: 0x1C1680C VA: 0x1C1680C
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB35C Offset: 0xDFB35C VA: 0xDFB35C
	// RVA: 0x1C16814 Offset: 0x1C16814 VA: 0x1C16814
	public string get_Comment() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB36C Offset: 0xDFB36C VA: 0xDFB36C
	// RVA: 0x1C1681C Offset: 0x1C1681C VA: 0x1C1681C
	private void set_Comment(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB37C Offset: 0xDFB37C VA: 0xDFB37C
	// RVA: 0x1C16824 Offset: 0x1C16824 VA: 0x1C16824
	public ProductHeaderValue get_Product() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB38C Offset: 0xDFB38C VA: 0xDFB38C
	// RVA: 0x1C1682C Offset: 0x1C1682C VA: 0x1C1682C
	private void set_Product(ProductHeaderValue value) { }

	// RVA: 0x1C16834 Offset: 0x1C16834 VA: 0x1C16834 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C1683C Offset: 0x1C1683C VA: 0x1C1683C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C16914 Offset: 0x1C16914 VA: 0x1C16914 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C16940 Offset: 0x1C16940 VA: 0x1C16940
	internal static bool TryParse(string input, int minimalCount, out List<ProductInfoHeaderValue> result) { }

	// RVA: 0x1C16A80 Offset: 0x1C16A80 VA: 0x1C16A80
	private static bool TryParseElement(Lexer lexer, out ProductInfoHeaderValue parsedValue) { }

	// RVA: 0x1C16C80 Offset: 0x1C16C80 VA: 0x1C16C80 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
