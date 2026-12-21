// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 552531-552567

public class NotNullConstraintViolationException : SQLiteException // TypeDefIndex: 10951
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48570 Offset: 0xE48570 VA: 0xE48570
	private IEnumerable<TableMapping.Column> <Columns>k__BackingField; // 0x90

	// Properties
	public IEnumerable<TableMapping.Column> Columns { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62948 Offset: 0xE62948 VA: 0xE62948
	// RVA: 0x2BE78F8 Offset: 0x2BE78F8 VA: 0x2BE78F8
	public IEnumerable<TableMapping.Column> get_Columns() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62958 Offset: 0xE62958 VA: 0xE62958
	// RVA: 0x2BE7900 Offset: 0x2BE7900 VA: 0x2BE7900
	protected void set_Columns(IEnumerable<TableMapping.Column> value) { }

	// RVA: 0x2BE7908 Offset: 0x2BE7908 VA: 0x2BE7908
	protected void .ctor(SQLite3.Result r, string message) { }

	// RVA: 0x2BE7914 Offset: 0x2BE7914 VA: 0x2BE7914
	protected void .ctor(SQLite3.Result r, string message, TableMapping mapping, object obj) { }

	// RVA: 0x2BE7A10 Offset: 0x2BE7A10 VA: 0x2BE7A10
	public static NotNullConstraintViolationException New(SQLite3.Result r, string message) { }

	// RVA: 0x2BE7A88 Offset: 0x2BE7A88 VA: 0x2BE7A88
	public static NotNullConstraintViolationException New(SQLite3.Result r, string message, TableMapping mapping, object obj) { }

	// RVA: 0x2BE7B10 Offset: 0x2BE7B10 VA: 0x2BE7B10
	public static NotNullConstraintViolationException New(SQLiteException exception, TableMapping mapping, object obj) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C9E8 Offset: 0xE3C9E8 VA: 0xE3C9E8
