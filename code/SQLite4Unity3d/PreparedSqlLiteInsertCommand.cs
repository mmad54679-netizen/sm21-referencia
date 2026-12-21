// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 554170-554245

public class PreparedSqlLiteInsertCommand : IDisposable // TypeDefIndex: 10987
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE48700 Offset: 0xE48700 VA: 0xE48700
	private bool <Initialized>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE48710 Offset: 0xE48710 VA: 0xE48710
	private SQLiteConnection <Connection>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE48720 Offset: 0xE48720 VA: 0xE48720
	private string <CommandText>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE48730 Offset: 0xE48730 VA: 0xE48730
	private IntPtr <Statement>k__BackingField; // 0x28
	internal static readonly IntPtr NullStatement; // 0x0

	// Properties
	public bool Initialized { get; set; }
	protected SQLiteConnection Connection { get; set; }
	public string CommandText { get; set; }
	protected IntPtr Statement { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62CDC Offset: 0xE62CDC VA: 0xE62CDC
	// RVA: 0x173F8B4 Offset: 0x173F8B4 VA: 0x173F8B4
	public bool get_Initialized() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62CEC Offset: 0xE62CEC VA: 0xE62CEC
	// RVA: 0x173F8BC Offset: 0x173F8BC VA: 0x173F8BC
	public void set_Initialized(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62CFC Offset: 0xE62CFC VA: 0xE62CFC
	// RVA: 0x173F8C8 Offset: 0x173F8C8 VA: 0x173F8C8
	protected SQLiteConnection get_Connection() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62D0C Offset: 0xE62D0C VA: 0xE62D0C
	// RVA: 0x173F8D0 Offset: 0x173F8D0 VA: 0x173F8D0
	protected void set_Connection(SQLiteConnection value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62D1C Offset: 0xE62D1C VA: 0xE62D1C
	// RVA: 0x173F8D8 Offset: 0x173F8D8 VA: 0x173F8D8
	public string get_CommandText() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62D2C Offset: 0xE62D2C VA: 0xE62D2C
	// RVA: 0x173F8E0 Offset: 0x173F8E0 VA: 0x173F8E0
	public void set_CommandText(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE62D3C Offset: 0xE62D3C VA: 0xE62D3C
	// RVA: 0x173F8E8 Offset: 0x173F8E8 VA: 0x173F8E8
	protected IntPtr get_Statement() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62D4C Offset: 0xE62D4C VA: 0xE62D4C
	// RVA: 0x173F8F0 Offset: 0x173F8F0 VA: 0x173F8F0
	protected void set_Statement(IntPtr value) { }

	// RVA: 0x173F8F8 Offset: 0x173F8F8 VA: 0x173F8F8
	internal void .ctor(SQLiteConnection conn) { }

	// RVA: 0x173F924 Offset: 0x173F924 VA: 0x173F924
	public int ExecuteNonQuery(object[] source) { }

	// RVA: 0x17403E8 Offset: 0x17403E8 VA: 0x17403E8 Slot: 5
	protected virtual IntPtr Prepare() { }

	// RVA: 0x17404C4 Offset: 0x17404C4 VA: 0x17404C4 Slot: 4
	public void Dispose() { }

	// RVA: 0x1740538 Offset: 0x1740538 VA: 0x1740538
	private void Dispose(bool disposing) { }

	// RVA: 0x17406A4 Offset: 0x17406A4 VA: 0x17406A4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1740710 Offset: 0x1740710 VA: 0x1740710
	private static void .cctor() { }
}

// Namespace: SQLite4Unity3d
