// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 553910-554013

public class SQLiteCommand // TypeDefIndex: 10984
{
	// Fields
	private SQLiteConnection _conn; // 0x10
	private List<SQLiteCommand.Binding> _bindings; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE486F0 Offset: 0xE486F0 VA: 0xE486F0
	private string <CommandText>k__BackingField; // 0x20
	internal static IntPtr NegativePointer; // 0x0

	// Properties
	public string CommandText { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE62C58 Offset: 0xE62C58 VA: 0xE62C58
	// RVA: 0x1741C1C Offset: 0x1741C1C VA: 0x1741C1C
	public string get_CommandText() { }

	[CompilerGeneratedAttribute] // RVA: 0xE62C68 Offset: 0xE62C68 VA: 0xE62C68
	// RVA: 0x1741C24 Offset: 0x1741C24 VA: 0x1741C24
	public void set_CommandText(string value) { }

	// RVA: 0x1741C2C Offset: 0x1741C2C VA: 0x1741C2C
	internal void .ctor(SQLiteConnection conn) { }

	// RVA: 0x1741CC0 Offset: 0x1741CC0 VA: 0x1741CC0
	public int ExecuteNonQuery() { }

	// RVA: -1 Offset: -1
	public IEnumerable<T> ExecuteDeferredQuery<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF0A4 Offset: 0x18DF0A4 VA: 0x18DF0A4
	|-SQLiteCommand.ExecuteDeferredQuery<object>
	*/

	// RVA: -1 Offset: -1
	public List<T> ExecuteQuery<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C91340 Offset: 0x1C91340 VA: 0x1C91340
	|-SQLiteCommand.ExecuteQuery<object>
	*/

	// RVA: -1 Offset: -1
	public List<T> ExecuteQuery<T>(TableMapping map) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C91404 Offset: 0x1C91404 VA: 0x1C91404
	|-SQLiteCommand.ExecuteQuery<object>
	*/

	// RVA: 0x1741FA4 Offset: 0x1741FA4 VA: 0x1741FA4 Slot: 4
	protected virtual void OnInstanceCreated(object obj) { }

	[IteratorStateMachineAttribute] // RVA: 0xE62C78 Offset: 0xE62C78 VA: 0xE62C78
	// RVA: -1 Offset: -1
	public IEnumerable<T> ExecuteDeferredQuery<T>(TableMapping map) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DF158 Offset: 0x18DF158 VA: 0x18DF158
	|-SQLiteCommand.ExecuteDeferredQuery<object>
	*/

	// RVA: -1 Offset: -1
	public T ExecuteScalar<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x175BC80 Offset: 0x175BC80 VA: 0x175BC80
	|-SQLiteCommand.ExecuteScalar<int>
	|
	|-RVA: 0x175BF1C Offset: 0x175BF1C VA: 0x175BF1C
	|-SQLiteCommand.ExecuteScalar<object>
	*/

	// RVA: 0x1741FA8 Offset: 0x1741FA8 VA: 0x1741FA8
	public void Bind(string name, object val) { }

	// RVA: 0x1742044 Offset: 0x1742044 VA: 0x1742044
	public void Bind(object val) { }

	// RVA: 0x1742050 Offset: 0x1742050 VA: 0x1742050 Slot: 3
	public override string ToString() { }

	// RVA: 0x1741F54 Offset: 0x1741F54 VA: 0x1741F54
	private IntPtr Prepare() { }

	// RVA: 0x1741F9C Offset: 0x1741F9C VA: 0x1741F9C
	private void Finalize(IntPtr stmt) { }

	// RVA: 0x1742264 Offset: 0x1742264 VA: 0x1742264
	private void BindAll(IntPtr stmt) { }

	// RVA: 0x173FBC0 Offset: 0x173FBC0 VA: 0x173FBC0
	internal static void BindParameter(IntPtr stmt, int index, object value, bool storeDateTimeAsTicks) { }

	// RVA: 0x17423F0 Offset: 0x17423F0 VA: 0x17423F0
	private object ReadCol(IntPtr stmt, int index, SQLite3.ColType type, Type clrType) { }

	// RVA: 0x1742C54 Offset: 0x1742C54 VA: 0x1742C54
	private static void .cctor() { }
}

// Namespace: 
