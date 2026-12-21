// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 553581-553690

public class TableMapping // TypeDefIndex: 10978
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48690 Offset: 0xE48690 VA: 0xE48690
	private Type <MappedType>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE486A0 Offset: 0xE486A0 VA: 0xE486A0
	private string <TableName>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE486B0 Offset: 0xE486B0 VA: 0xE486B0
	private TableMapping.Column[] <Columns>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE486C0 Offset: 0xE486C0 VA: 0xE486C0
	private TableMapping.Column <PK>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE486D0 Offset: 0xE486D0 VA: 0xE486D0
	private string <GetByPrimaryKeySql>k__BackingField; // 0x30
	private TableMapping.Column _autoPk; // 0x38
	private TableMapping.Column[] _insertColumns; // 0x40
	private TableMapping.Column[] _insertOrReplaceColumns; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE486E0 Offset: 0xE486E0 VA: 0xE486E0
	private bool <HasAutoIncPK>k__BackingField; // 0x50
	private PreparedSqlLiteInsertCommand _insertCommand; // 0x58
	private string _insertCommandExtra; // 0x60

	// Properties
	public Type MappedType { get; set; }
	public string TableName { get; set; }
	public TableMapping.Column[] Columns { get; set; }
	public TableMapping.Column PK { get; set; }
	public string GetByPrimaryKeySql { get; set; }
	public bool HasAutoIncPK { get; set; }
	public TableMapping.Column[] InsertColumns { get; }
	public TableMapping.Column[] InsertOrReplaceColumns { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62B98 Offset: 0xE62B98 VA: 0xE62B98
	// RVA: 0x1748AB0 Offset: 0x1748AB0 VA: 0x1748AB0
	public Type get_MappedType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BA8 Offset: 0xE62BA8 VA: 0xE62BA8
	// RVA: 0x1748AB8 Offset: 0x1748AB8 VA: 0x1748AB8
	private void set_MappedType(Type value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BB8 Offset: 0xE62BB8 VA: 0xE62BB8
	// RVA: 0x1748AC0 Offset: 0x1748AC0 VA: 0x1748AC0
	public string get_TableName() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BC8 Offset: 0xE62BC8 VA: 0xE62BC8
	// RVA: 0x1748AC8 Offset: 0x1748AC8 VA: 0x1748AC8
	private void set_TableName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BD8 Offset: 0xE62BD8 VA: 0xE62BD8
	// RVA: 0x1748AD0 Offset: 0x1748AD0 VA: 0x1748AD0
	public TableMapping.Column[] get_Columns() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BE8 Offset: 0xE62BE8 VA: 0xE62BE8
	// RVA: 0x1748AD8 Offset: 0x1748AD8 VA: 0x1748AD8
	private void set_Columns(TableMapping.Column[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62BF8 Offset: 0xE62BF8 VA: 0xE62BF8
	// RVA: 0x1748AE0 Offset: 0x1748AE0 VA: 0x1748AE0
	public TableMapping.Column get_PK() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C08 Offset: 0xE62C08 VA: 0xE62C08
	// RVA: 0x1748AE8 Offset: 0x1748AE8 VA: 0x1748AE8
	private void set_PK(TableMapping.Column value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C18 Offset: 0xE62C18 VA: 0xE62C18
	// RVA: 0x1748AF0 Offset: 0x1748AF0 VA: 0x1748AF0
	public string get_GetByPrimaryKeySql() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C28 Offset: 0xE62C28 VA: 0xE62C28
	// RVA: 0x1748AF8 Offset: 0x1748AF8 VA: 0x1748AF8
	private void set_GetByPrimaryKeySql(string value) { }

	// RVA: 0x1743DC8 Offset: 0x1743DC8 VA: 0x1743DC8
	public void .ctor(Type type, CreateFlags createFlags = 0) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C38 Offset: 0xE62C38 VA: 0xE62C38
	// RVA: 0x1748E3C Offset: 0x1748E3C VA: 0x1748E3C
	public bool get_HasAutoIncPK() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C48 Offset: 0xE62C48 VA: 0xE62C48
	// RVA: 0x1748E44 Offset: 0x1748E44 VA: 0x1748E44
	private void set_HasAutoIncPK(bool value) { }

	// RVA: 0x1747204 Offset: 0x1747204 VA: 0x1747204
	public void SetAutoIncPK(object obj, long id) { }

	// RVA: 0x1746FEC Offset: 0x1746FEC VA: 0x1746FEC
	public TableMapping.Column[] get_InsertColumns() { }

	// RVA: 0x1747104 Offset: 0x1747104 VA: 0x1747104
	public TableMapping.Column[] get_InsertOrReplaceColumns() { }

	// RVA: 0x1748E78 Offset: 0x1748E78 VA: 0x1748E78
	public TableMapping.Column FindColumnWithPropertyName(string propertyName) { }

	// RVA: 0x1748F40 Offset: 0x1748F40 VA: 0x1748F40
	public TableMapping.Column FindColumn(string columnName) { }

	// RVA: 0x1747164 Offset: 0x1747164 VA: 0x1747164
	public PreparedSqlLiteInsertCommand GetInsertCommand(SQLiteConnection conn, string extra) { }

	// RVA: 0x1749008 Offset: 0x1749008 VA: 0x1749008
	private PreparedSqlLiteInsertCommand CreateInsertCommand(SQLiteConnection conn, string extra) { }

	// RVA: 0x1747D18 Offset: 0x1747D18 VA: 0x1747D18
	protected internal void Dispose() { }
}

// Namespace: 
