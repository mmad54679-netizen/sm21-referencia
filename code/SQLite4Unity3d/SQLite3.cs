// namespace: SQLite4Unity3d
// kind: class
// source: dump.cs lines 554690-554824

public static class SQLite3 // TypeDefIndex: 10993
{
	// Methods

	// RVA: 0x174071C Offset: 0x174071C VA: 0x174071C
	public static extern SQLite3.Result Open(string filename, out IntPtr db) { }

	// RVA: 0x17407C4 Offset: 0x17407C4 VA: 0x17407C4
	public static extern SQLite3.Result Open(string filename, out IntPtr db, int flags, IntPtr zvfs) { }

	// RVA: 0x1740884 Offset: 0x1740884 VA: 0x1740884
	public static extern SQLite3.Result Open(byte[] filename, out IntPtr db, int flags, IntPtr zvfs) { }

	// RVA: 0x1740934 Offset: 0x1740934 VA: 0x1740934
	public static extern SQLite3.Result Open16(string filename, out IntPtr db) { }

	// RVA: 0x17409CC Offset: 0x17409CC VA: 0x17409CC
	public static extern SQLite3.Result EnableLoadExtension(IntPtr db, int onoff) { }

	// RVA: 0x1740A5C Offset: 0x1740A5C VA: 0x1740A5C
	public static extern SQLite3.Result Close(IntPtr db) { }

	// RVA: 0x1740ADC Offset: 0x1740ADC VA: 0x1740ADC
	public static extern SQLite3.Result Initialize() { }

	// RVA: 0x1740B50 Offset: 0x1740B50 VA: 0x1740B50
	public static extern SQLite3.Result Shutdown() { }

	// RVA: 0x1740BC4 Offset: 0x1740BC4 VA: 0x1740BC4
	public static extern SQLite3.Result Config(SQLite3.ConfigOption option) { }

	// RVA: 0x1740C44 Offset: 0x1740C44 VA: 0x1740C44
	public static extern int SetDirectory(uint directoryType, string directoryPath) { }

	// RVA: 0x1740CD8 Offset: 0x1740CD8 VA: 0x1740CD8
	public static extern SQLite3.Result BusyTimeout(IntPtr db, int milliseconds) { }

	// RVA: 0x1740180 Offset: 0x1740180 VA: 0x1740180
	public static extern int Changes(IntPtr db) { }

	// RVA: 0x1740D68 Offset: 0x1740D68 VA: 0x1740D68
	public static extern SQLite3.Result Prepare2(IntPtr db, string sql, int numBytes, out IntPtr stmt, IntPtr pzTail) { }

	// RVA: 0x174040C Offset: 0x174040C VA: 0x174040C
	public static IntPtr Prepare2(IntPtr db, string query) { }

	// RVA: 0x1740100 Offset: 0x1740100 VA: 0x1740100
	public static extern SQLite3.Result Step(IntPtr stmt) { }

	// RVA: 0x1740200 Offset: 0x1740200 VA: 0x1740200
	public static extern SQLite3.Result Reset(IntPtr stmt) { }

	// RVA: 0x1740624 Offset: 0x1740624 VA: 0x1740624
	public static extern SQLite3.Result Finalize(IntPtr stmt) { }

	// RVA: 0x1740E34 Offset: 0x1740E34 VA: 0x1740E34
	public static extern long LastInsertRowid(IntPtr db) { }

	// RVA: 0x1740EB4 Offset: 0x1740EB4 VA: 0x1740EB4
	public static extern IntPtr Errmsg(IntPtr db) { }

	// RVA: 0x1740280 Offset: 0x1740280 VA: 0x1740280
	public static string GetErrmsg(IntPtr db) { }

	// RVA: 0x1740F34 Offset: 0x1740F34 VA: 0x1740F34
	public static extern int BindParameterIndex(IntPtr stmt, string name) { }

	// RVA: 0x1740FE0 Offset: 0x1740FE0 VA: 0x1740FE0
	public static extern int BindNull(IntPtr stmt, int index) { }

	// RVA: 0x1741070 Offset: 0x1741070 VA: 0x1741070
	public static extern int BindInt(IntPtr stmt, int index, int val) { }

	// RVA: 0x1741104 Offset: 0x1741104 VA: 0x1741104
	public static extern int BindInt64(IntPtr stmt, int index, long val) { }

	// RVA: 0x174119C Offset: 0x174119C VA: 0x174119C
	public static extern int BindDouble(IntPtr stmt, int index, double val) { }

	// RVA: 0x174123C Offset: 0x174123C VA: 0x174123C
	public static extern int BindText(IntPtr stmt, int index, string val, int n, IntPtr free) { }

	// RVA: 0x17412F0 Offset: 0x17412F0 VA: 0x17412F0
	public static extern int BindBlob(IntPtr stmt, int index, byte[] val, int n, IntPtr free) { }

	// RVA: 0x17413A8 Offset: 0x17413A8 VA: 0x17413A8
	public static extern int ColumnCount(IntPtr stmt) { }

	// RVA: 0x1741428 Offset: 0x1741428 VA: 0x1741428
	public static extern IntPtr ColumnName(IntPtr stmt, int index) { }

	// RVA: 0x17414B8 Offset: 0x17414B8 VA: 0x17414B8
	private static extern IntPtr ColumnName16Internal(IntPtr stmt, int index) { }

	// RVA: 0x1741548 Offset: 0x1741548 VA: 0x1741548
	public static string ColumnName16(IntPtr stmt, int index) { }

	// RVA: 0x17415D0 Offset: 0x17415D0 VA: 0x17415D0
	public static extern SQLite3.ColType ColumnType(IntPtr stmt, int index) { }

	// RVA: 0x1741660 Offset: 0x1741660 VA: 0x1741660
	public static extern int ColumnInt(IntPtr stmt, int index) { }

	// RVA: 0x17416F0 Offset: 0x17416F0 VA: 0x17416F0
	public static extern long ColumnInt64(IntPtr stmt, int index) { }

	// RVA: 0x1741780 Offset: 0x1741780 VA: 0x1741780
	public static extern double ColumnDouble(IntPtr stmt, int index) { }

	// RVA: 0x1741810 Offset: 0x1741810 VA: 0x1741810
	public static extern IntPtr ColumnText(IntPtr stmt, int index) { }

	// RVA: 0x17418A0 Offset: 0x17418A0 VA: 0x17418A0
	public static extern IntPtr ColumnText16(IntPtr stmt, int index) { }

	// RVA: 0x1741930 Offset: 0x1741930 VA: 0x1741930
	public static extern IntPtr ColumnBlob(IntPtr stmt, int index) { }

	// RVA: 0x17419C0 Offset: 0x17419C0 VA: 0x17419C0
	public static extern int ColumnBytes(IntPtr stmt, int index) { }

	// RVA: 0x1741A50 Offset: 0x1741A50 VA: 0x1741A50
	public static string ColumnString(IntPtr stmt, int index) { }

	// RVA: 0x1741AD8 Offset: 0x1741AD8 VA: 0x1741AD8
	public static byte[] ColumnByteArray(IntPtr stmt, int index) { }

	// RVA: 0x1740368 Offset: 0x1740368 VA: 0x1740368
	public static extern SQLite3.ExtendedResult ExtendedErrCode(IntPtr db) { }

	// RVA: 0x1741BA8 Offset: 0x1741BA8 VA: 0x1741BA8
	public static extern int LibVersionNumber() { }
}

// Namespace: 
