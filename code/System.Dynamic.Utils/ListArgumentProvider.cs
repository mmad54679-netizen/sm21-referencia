// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259537-259563

internal sealed class ListArgumentProvider : ListProvider<Expression> // TypeDefIndex: 3732
{
	// Fields
	private readonly IArgumentProvider _provider; // 0x10
	private readonly Expression _arg0; // 0x18

	// Properties
	protected override Expression First { get; }
	protected override int ElementCount { get; }

	// Methods

	// RVA: 0x22B9514 Offset: 0x22B9514 VA: 0x22B9514
	internal void .ctor(IArgumentProvider provider, Expression arg0) { }

	// RVA: 0x22BA99C Offset: 0x22BA99C VA: 0x22BA99C Slot: 18
	protected override Expression get_First() { }

	// RVA: 0x22BA9A4 Offset: 0x22BA9A4 VA: 0x22BA9A4 Slot: 19
	protected override int get_ElementCount() { }

	// RVA: 0x22BAA58 Offset: 0x22BAA58 VA: 0x22BAA58 Slot: 20
	protected override Expression GetElement(int index) { }
}

// Namespace: System.Dynamic.Utils
[ExtensionAttribute] // RVA: 0xDA64FC Offset: 0xDA64FC VA: 0xDA64FC
