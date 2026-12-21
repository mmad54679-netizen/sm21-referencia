// namespace: System.Data
// kind: class
// source: dump.cs lines 324525-324604

internal class BinaryNode : ExpressionNode // TypeDefIndex: 5363
{
	// Fields
	internal int _op; // 0x18
	internal ExpressionNode _left; // 0x20
	internal ExpressionNode _right; // 0x28

	// Methods

	// RVA: 0x2022264 Offset: 0x2022264 VA: 0x2022264
	internal void .ctor(DataTable table, int op, ExpressionNode left, ExpressionNode right) { }

	// RVA: 0x20222A4 Offset: 0x20222A4 VA: 0x20222A4 Slot: 5
	internal override void Bind(DataTable table, List<DataColumn> list) { }

	// RVA: 0x2022304 Offset: 0x2022304 VA: 0x2022304 Slot: 6
	internal override object Eval() { }

	// RVA: 0x2022318 Offset: 0x2022318 VA: 0x2022318 Slot: 7
	internal override object Eval(DataRow row, DataRowVersion version) { }

	// RVA: 0x2027C20 Offset: 0x2027C20 VA: 0x2027C20 Slot: 8
	internal override object Eval(int[] recordNos) { }

	// RVA: 0x2027C3C Offset: 0x2027C3C VA: 0x2027C3C Slot: 9
	internal override bool IsConstant() { }

	// RVA: 0x2027C94 Offset: 0x2027C94 VA: 0x2027C94 Slot: 10
	internal override bool IsTableConstant() { }

	// RVA: 0x2027CEC Offset: 0x2027CEC VA: 0x2027CEC Slot: 11
	internal override bool HasLocalAggregate() { }

	// RVA: 0x2027D44 Offset: 0x2027D44 VA: 0x2027D44 Slot: 12
	internal override bool HasRemoteAggregate() { }

	// RVA: 0x2027D9C Offset: 0x2027D9C VA: 0x2027D9C Slot: 14
	internal override bool DependsOn(DataColumn column) { }

	// RVA: 0x2027E04 Offset: 0x2027E04 VA: 0x2027E04 Slot: 13
	internal override ExpressionNode Optimize() { }

	// RVA: 0x202801C Offset: 0x202801C VA: 0x202801C
	internal void SetTypeMismatchError(int op, Type left, Type right) { }

	// RVA: 0x2028080 Offset: 0x2028080 VA: 0x2028080
	private static object Eval(ExpressionNode expr, DataRow row, DataRowVersion version, int[] recordNos) { }

	// RVA: 0x20280AC Offset: 0x20280AC VA: 0x20280AC
	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op) { }

	// RVA: 0x20280B4 Offset: 0x20280B4 VA: 0x20280B4
	internal int BinaryCompare(object vLeft, object vRight, StorageType resultType, int op, CompareInfo comparer) { }

	// RVA: 0x2022334 Offset: 0x2022334 VA: 0x2022334
	private object EvalBinaryOp(int op, ExpressionNode left, ExpressionNode right, DataRow row, DataRowVersion version, int[] recordNos) { }

	// RVA: 0x202989C Offset: 0x202989C VA: 0x202989C
	private BinaryNode.DataTypePrecedence GetPrecedence(StorageType storageType) { }

	// RVA: 0x20298C0 Offset: 0x20298C0 VA: 0x20298C0
	private static StorageType GetPrecedenceType(BinaryNode.DataTypePrecedence code) { }

	// RVA: 0x20298E4 Offset: 0x20298E4 VA: 0x20298E4
	private bool IsMixed(StorageType left, StorageType right) { }

	// RVA: 0x2029954 Offset: 0x2029954 VA: 0x2029954
	private bool IsMixedSql(StorageType left, StorageType right) { }

	// RVA: 0x2029454 Offset: 0x2029454 VA: 0x2029454
	internal StorageType ResultType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	// RVA: 0x2029104 Offset: 0x2029104 VA: 0x2029104
	internal StorageType ResultSqlType(StorageType left, StorageType right, bool lc, bool rc, int op) { }

	// RVA: 0x20299C4 Offset: 0x20299C4 VA: 0x20299C4
	private int SqlResultType(int typeCode) { }
}

// Namespace: 
