// namespace: System.Data
// kind: class
// source: dump.cs lines 325269-325339

internal sealed class FunctionNode : ExpressionNode // TypeDefIndex: 5379
{
	// Fields
	internal readonly string _name; // 0x18
	internal readonly int _info; // 0x20
	internal int _argumentCount; // 0x24
	internal ExpressionNode[] _arguments; // 0x28
	private static readonly Function[] s_funcs; // 0x0

	// Properties
	internal FunctionId Aggregate { get; }
	internal bool IsAggregate { get; }

	// Methods

	// RVA: 0x1F861C4 Offset: 0x1F861C4 VA: 0x1F861C4
	internal void .ctor(DataTable table, string name) { }

	// RVA: 0x1F866F8 Offset: 0x1F866F8 VA: 0x1F866F8
	internal void AddArgument(ExpressionNode argument) { }

	// RVA: 0x1F8AE28 Offset: 0x1F8AE28 VA: 0x1F8AE28 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x1F8B0E4 Offset: 0x1F8B0E4 VA: 0x1F8B0E4 Slot: 6
	internal override object Eval() { }

	// RVA: 0x1F8B0F8 Offset: 0x1F8B0F8 VA: 0x1F8B0F8 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x1F8D47C Offset: 0x1F8D47C VA: 0x1F8D47C Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x1F8D4D4 Offset: 0x1F8D4D4 VA: 0x1F8D4D4 Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x1F8D570 Offset: 0x1F8D570 VA: 0x1F8D570 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x1F8D5F8 Offset: 0x1F8D5F8 VA: 0x1F8D5F8 Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x1F8D680 Offset: 0x1F8D680 VA: 0x1F8D680 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x1F8D708 Offset: 0x1F8D708 VA: 0x1F8D708 Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x1F8D7A4 Offset: 0x1F8D7A4 VA: 0x1F8D7A4 Slot: 13
	internal override ExpressionNode Optimize() { }

	// RVA: 0x1F8BB2C Offset: 0x1F8BB2C VA: 0x1F8BB2C
	private Type GetDataType(ExpressionNode node) { }

	// RVA: 0x1F8BDA0 Offset: 0x1F8BDA0 VA: 0x1F8BDA0
	private object EvalFunction(FunctionId id, object[] argumentValues, DataRow row, DataRowVersion version) { }

	// RVA: 0x1F8639C Offset: 0x1F8639C VA: 0x1F8639C
	internal FunctionId get_Aggregate() { }

	// RVA: 0x1F8D95C Offset: 0x1F8D95C VA: 0x1F8D95C
	internal bool get_IsAggregate() { }

	// RVA: 0x1F868EC Offset: 0x1F868EC VA: 0x1F868EC
	internal void Check() { }

	// RVA: 0x1F8DBD8 Offset: 0x1F8DBD8 VA: 0x1F8DBD8
	private static void .cctor() { }
}

// Namespace: System.Data
