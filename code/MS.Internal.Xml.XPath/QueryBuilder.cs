// namespace: MS.Internal.Xml.XPath
// kind: class
// source: dump.cs lines 174708-174761

internal sealed class QueryBuilder // TypeDefIndex: 1747
{
	// Fields
	private string query; // 0x10
	private bool allowVar; // 0x18
	private bool allowKey; // 0x19
	private bool allowCurrent; // 0x1A
	private bool needContext; // 0x1B
	private BaseAxisQuery firstInput; // 0x20
	private int parseDepth; // 0x28

	// Methods

	// RVA: 0x24F5A68 Offset: 0x24F5A68 VA: 0x24F5A68
	private void Reset() { }

	// RVA: 0x24F5A74 Offset: 0x24F5A74 VA: 0x24F5A74
	private Query ProcessAxis(Axis root, QueryBuilder.Flags flags, out QueryBuilder.Props props) { }

	// RVA: 0x24F6424 Offset: 0x24F6424 VA: 0x24F6424
	private bool CanBeNumber(Query q) { }

	// RVA: 0x24F6488 Offset: 0x24F6488 VA: 0x24F6488
	private Query ProcessFilter(Filter root, QueryBuilder.Flags flags, out QueryBuilder.Props props) { }

	// RVA: 0x24F6870 Offset: 0x24F6870 VA: 0x24F6870
	private Query ProcessOperator(Operator root, out QueryBuilder.Props props) { }

	// RVA: 0x24F6A3C Offset: 0x24F6A3C VA: 0x24F6A3C
	private Query ProcessVariable(Variable root) { }

	// RVA: 0x24F6B38 Offset: 0x24F6B38 VA: 0x24F6B38
	private Query ProcessFunction(Function root, out QueryBuilder.Props props) { }

	// RVA: 0x24F7188 Offset: 0x24F7188 VA: 0x24F7188
	private List<Query> ProcessArguments(ArrayList args, out QueryBuilder.Props props) { }

	// RVA: 0x24F60A4 Offset: 0x24F60A4 VA: 0x24F60A4
	private Query ProcessNode(AstNode root, QueryBuilder.Flags flags, out QueryBuilder.Props props) { }

	// RVA: 0x24F7344 Offset: 0x24F7344 VA: 0x24F7344
	private Query Build(AstNode root, string query) { }

	// RVA: 0x24F7378 Offset: 0x24F7378 VA: 0x24F7378
	internal Query Build(string query, bool allowVar, bool allowKey) { }

	// RVA: 0x24F750C Offset: 0x24F750C VA: 0x24F750C
	internal Query Build(string query, out bool needContext) { }

	// RVA: 0x24F7540 Offset: 0x24F7540 VA: 0x24F7540
	public void .ctor() { }
}

// Namespace: 
