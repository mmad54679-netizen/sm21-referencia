// namespace: System.Data
// kind: class
// source: dump.cs lines 324778-324866

internal abstract class ExpressionNode // TypeDefIndex: 5368
{
	// Fields
	private DataTable _table; // 0x10

	// Properties
	internal IFormatProvider FormatProvider { get; }
	internal virtual bool IsSqlColumn { get; }
	protected DataTable table { get; }

	// Methods

	// RVA: 0x1F84878 Offset: 0x1F84878 VA: 0x1F84878
	protected void .ctor(DataTable table) { }

	// RVA: 0x1F848A4 Offset: 0x1F848A4 VA: 0x1F848A4
	internal IFormatProvider get_FormatProvider() { }

	// RVA: 0x1F84920 Offset: 0x1F84920 VA: 0x1F84920 Slot: 4
	internal virtual bool get_IsSqlColumn() { }

	// RVA: 0x1F84928 Offset: 0x1F84928 VA: 0x1F84928
	protected DataTable get_table() { }

	// RVA: 0x1F84930 Offset: 0x1F84930 VA: 0x1F84930
	protected void BindTable(DataTable table) { }

	// RVA: -1 Offset: -1 Slot: 5
	internal abstract void Bind(DataTable table, List<DataColumn> list);

	// RVA: -1 Offset: -1 Slot: 6
	internal abstract object Eval();

	// RVA: -1 Offset: -1 Slot: 7
	internal abstract object Eval(DataRow row, DataRowVersion version);

	// RVA: -1 Offset: -1 Slot: 8
	internal abstract object Eval(int[] recordNos);

	// RVA: -1 Offset: -1 Slot: 9
	internal abstract bool IsConstant();

	// RVA: -1 Offset: -1 Slot: 10
	internal abstract bool IsTableConstant();

	// RVA: -1 Offset: -1 Slot: 11
	internal abstract bool HasLocalAggregate();

	// RVA: -1 Offset: -1 Slot: 12
	internal abstract bool HasRemoteAggregate();

	// RVA: -1 Offset: -1 Slot: 13
	internal abstract ExpressionNode Optimize();

	// RVA: 0x1F84938 Offset: 0x1F84938 VA: 0x1F84938 Slot: 14
	internal virtual bool DependsOn(DataColumn column) { }

	// RVA: 0x1F84940 Offset: 0x1F84940 VA: 0x1F84940
	internal static bool IsInteger(StorageType type) { }

	// RVA: 0x1F84964 Offset: 0x1F84964 VA: 0x1F84964
	internal static bool IsIntegerSql(StorageType type) { }

	// RVA: 0x1F8499C Offset: 0x1F8499C VA: 0x1F8499C
	internal static bool IsSigned(StorageType type) { }

	// RVA: 0x1F84A04 Offset: 0x1F84A04 VA: 0x1F84A04
	internal static bool IsSignedSql(StorageType type) { }

	// RVA: 0x1F84A7C Offset: 0x1F84A7C VA: 0x1F84A7C
	internal static bool IsUnsigned(StorageType type) { }

	// RVA: 0x1F84AA8 Offset: 0x1F84AA8 VA: 0x1F84AA8
	internal static bool IsUnsignedSql(StorageType type) { }

	// RVA: 0x1F84AE4 Offset: 0x1F84AE4 VA: 0x1F84AE4
	internal static bool IsNumeric(StorageType type) { }

	// RVA: 0x1F84B04 Offset: 0x1F84B04 VA: 0x1F84B04
	internal static bool IsNumericSql(StorageType type) { }

	// RVA: 0x1F849E4 Offset: 0x1F849E4 VA: 0x1F849E4
	internal static bool IsFloat(StorageType type) { }

	// RVA: 0x1F84A40 Offset: 0x1F84A40 VA: 0x1F84A40
	internal static bool IsFloatSql(StorageType type) { }
}

// Namespace: System.Data
