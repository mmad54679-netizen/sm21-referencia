// namespace: System.Data
// kind: class
// source: dump.cs lines 324713-324777

internal sealed class DataExpression : IFilter // TypeDefIndex: 5367
{
	// Fields
	internal string _originalExpression; // 0x10
	private bool _parsed; // 0x18
	private bool _bound; // 0x19
	private ExpressionNode _expr; // 0x20
	private DataTable _table; // 0x28
	private readonly StorageType _storageType; // 0x30
	private readonly Type _dataType; // 0x38
	private DataColumn[] _dependency; // 0x40

	// Properties
	internal string Expression { get; }
	internal bool HasValue { get; }

	// Methods

	// RVA: 0x223FC20 Offset: 0x223FC20 VA: 0x223FC20
	internal void .ctor(DataTable table, string expression) { }

	// RVA: 0x2238D34 Offset: 0x2238D34 VA: 0x2238D34
	internal void .ctor(DataTable table, string expression, Type type) { }

	// RVA: 0x2238CDC Offset: 0x2238CDC VA: 0x2238CDC
	internal string get_Expression() { }

	// RVA: 0x2238F08 Offset: 0x2238F08 VA: 0x2238F08
	internal bool get_HasValue() { }

	// RVA: 0x2239D2C Offset: 0x2239D2C VA: 0x2239D2C
	internal void Bind(DataTable table) { }

	// RVA: 0x2238FFC Offset: 0x2238FFC VA: 0x2238FFC
	internal bool DependsOn(DataColumn column) { }

	// RVA: 0x223FC28 Offset: 0x223FC28 VA: 0x223FC28
	internal object Evaluate() { }

	// RVA: 0x223FC34 Offset: 0x223FC34 VA: 0x223FC34
	internal object Evaluate(DataRow row, DataRowVersion version) { }

	// RVA: 0x223FE2C Offset: 0x223FE2C VA: 0x223FE2C Slot: 4
	public bool Invoke(DataRow row, DataRowVersion version) { }

	// RVA: 0x22401BC Offset: 0x22401BC VA: 0x22401BC
	internal DataColumn[] GetDependency() { }

	// RVA: 0x22401C4 Offset: 0x22401C4 VA: 0x22401C4
	internal bool IsTableAggregate() { }

	// RVA: 0x22401DC Offset: 0x22401DC VA: 0x22401DC
	internal static bool IsUnknown(object value) { }

	// RVA: 0x2240244 Offset: 0x2240244 VA: 0x2240244
	internal bool HasLocalAggregate() { }

	// RVA: 0x224025C Offset: 0x224025C VA: 0x224025C
	internal bool HasRemoteAggregate() { }

	// RVA: 0x223FF44 Offset: 0x223FF44 VA: 0x223FF44
	internal static bool ToBoolean(object value) { }
}

// Namespace: System.Data
