// namespace: System
// kind: class
// source: dump.cs lines 210227-210278

public class UriBuilder // TypeDefIndex: 2554
{
	// Fields
	private bool _changed; // 0x10
	private string _fragment; // 0x18
	private string _host; // 0x20
	private string _password; // 0x28
	private string _path; // 0x30
	private int _port; // 0x38
	private string _query; // 0x40
	private string _scheme; // 0x48
	private string _schemeDelimiter; // 0x50
	private Uri _uri; // 0x58
	private string _username; // 0x60

	// Properties
	public string Host { set; }
	public string Path { set; }
	public string Scheme { set; }
	public Uri Uri { get; }

	// Methods

	// RVA: 0x262E5D4 Offset: 0x262E5D4 VA: 0x262E5D4
	public void .ctor() { }

	// RVA: 0x262E6D8 Offset: 0x262E6D8 VA: 0x262E6D8
	public void set_Host(string value) { }

	// RVA: 0x262E7BC Offset: 0x262E7BC VA: 0x262E7BC
	public void set_Path(string value) { }

	// RVA: 0x262E878 Offset: 0x262E878 VA: 0x262E878
	public void set_Scheme(string value) { }

	// RVA: 0x262E9B0 Offset: 0x262E9B0 VA: 0x262E9B0
	public Uri get_Uri() { }

	// RVA: 0x262EBA4 Offset: 0x262EBA4 VA: 0x262EBA4 Slot: 0
	public override bool Equals(object rparam) { }

	// RVA: 0x262EC04 Offset: 0x262EC04 VA: 0x262EC04 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x262EA58 Offset: 0x262EA58 VA: 0x262EA58
	private void SetFieldsFromUri(Uri uri) { }

	// RVA: 0x262EC28 Offset: 0x262EC28 VA: 0x262EC28 Slot: 3
	public override string ToString() { }
}

// Namespace: System
