// namespace: System.Data
// kind: class
// source: dump.cs lines 320726-320776

internal sealed class DataError // TypeDefIndex: 5310
{
	// Fields
	private string _rowError; // 0x10
	private int _count; // 0x18
	private DataError.ColumnError[] _errorList; // 0x20

	// Properties
	internal string Text { get; set; }
	internal bool HasErrors { get; }

	// Methods

	// RVA: 0x223F408 Offset: 0x223F408 VA: 0x223F408
	internal void .ctor() { }

	// RVA: 0x223F468 Offset: 0x223F468 VA: 0x223F468
	internal void .ctor(string rowError) { }

	// RVA: 0x223F578 Offset: 0x223F578 VA: 0x223F578
	internal string get_Text() { }

	// RVA: 0x223F580 Offset: 0x223F580 VA: 0x223F580
	internal void set_Text(string value) { }

	// RVA: 0x223F5E8 Offset: 0x223F5E8 VA: 0x223F5E8
	internal bool get_HasErrors() { }

	// RVA: 0x223F61C Offset: 0x223F61C VA: 0x223F61C
	internal void SetColumnError(DataColumn column, string error) { }

	// RVA: 0x223F94C Offset: 0x223F94C VA: 0x223F94C
	internal string GetColumnError(DataColumn column) { }

	// RVA: 0x223F72C Offset: 0x223F72C VA: 0x223F72C
	internal void Clear(DataColumn column) { }

	// RVA: 0x223FA00 Offset: 0x223FA00 VA: 0x223FA00
	internal void Clear() { }

	// RVA: 0x223FABC Offset: 0x223FABC VA: 0x223FABC
	internal DataColumn[] GetColumnsInError() { }

	// RVA: 0x223F510 Offset: 0x223F510 VA: 0x223F510
	private void SetText(string errorText) { }

	// RVA: 0x223F7F8 Offset: 0x223F7F8 VA: 0x223F7F8
	internal int IndexOf(DataColumn column) { }
}

// Namespace: 
