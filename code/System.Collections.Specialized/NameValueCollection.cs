// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225713-225776

public class NameValueCollection : NameObjectCollectionBase // TypeDefIndex: 3008
{
	// Fields
	private string[] _all; // 0x50
	private string[] _allKeys; // 0x58

	// Properties
	public string Item { get; set; }

	// Methods

	// RVA: 0x2265EEC Offset: 0x2265EEC VA: 0x2265EEC
	public void .ctor() { }

	// RVA: 0x2265F50 Offset: 0x2265F50 VA: 0x2265F50
	public void .ctor(int capacity, IEqualityComparer equalityComparer) { }

	// RVA: 0x2265FD4 Offset: 0x2265FD4 VA: 0x2265FD4
	internal void .ctor(DBNull dummy) { }

	// RVA: 0x226603C Offset: 0x226603C VA: 0x226603C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x22660B8 Offset: 0x22660B8 VA: 0x22660B8
	protected void InvalidateCachedArrays() { }

	// RVA: 0x22660C0 Offset: 0x22660C0 VA: 0x22660C0
	private static string GetAsOneString(ArrayList list) { }

	// RVA: 0x2266278 Offset: 0x2266278 VA: 0x2266278
	private static string[] GetAsStringArray(ArrayList list) { }

	// RVA: 0x2266328 Offset: 0x2266328 VA: 0x2266328 Slot: 14
	public virtual void Add(string name, string value) { }

	// RVA: 0x2266498 Offset: 0x2266498 VA: 0x2266498 Slot: 15
	public virtual string Get(string name) { }

	// RVA: 0x2266534 Offset: 0x2266534 VA: 0x2266534 Slot: 16
	public virtual string[] GetValues(string name) { }

	// RVA: 0x22665D0 Offset: 0x22665D0 VA: 0x22665D0 Slot: 17
	public virtual void Set(string name, string value) { }

	// RVA: 0x22666B8 Offset: 0x22666B8 VA: 0x22666B8 Slot: 18
	public virtual void Remove(string name) { }

	// RVA: 0x22666C0 Offset: 0x22666C0 VA: 0x22666C0
	public string get_Item(string name) { }

	// RVA: 0x22666D0 Offset: 0x22666D0 VA: 0x22666D0
	public void set_Item(string name, string value) { }

	// RVA: 0x22666E0 Offset: 0x22666E0 VA: 0x22666E0 Slot: 19
	public virtual string Get(int index) { }

	// RVA: 0x2266774 Offset: 0x2266774 VA: 0x2266774 Slot: 20
	public virtual string[] GetValues(int index) { }

	// RVA: 0x2266808 Offset: 0x2266808 VA: 0x2266808 Slot: 21
	public virtual string GetKey(int index) { }
}

// Namespace: System.Collections.Specialized
