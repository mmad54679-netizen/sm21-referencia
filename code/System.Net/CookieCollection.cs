// namespace: System.Net
// kind: class
// source: dump.cs lines 220217-220275

public class CookieCollection : ICollection, IEnumerable // TypeDefIndex: 2872
{
	// Fields
	internal int m_version; // 0x10
	private ArrayList m_list; // 0x18
	private DateTime m_TimeStamp; // 0x20
	private bool m_has_other_versions; // 0x28
	[OptionalFieldAttribute] // RVA: 0xDA4364 Offset: 0xDA4364 VA: 0xDA4364
	private bool m_IsReadOnly; // 0x29

	// Properties
	public Cookie Item { get; }
	public int Count { get; }
	public object SyncRoot { get; }
	internal bool IsOtherVersionSeen { get; }

	// Methods

	// RVA: 0x1A0F128 Offset: 0x1A0F128 VA: 0x1A0F128
	public void .ctor() { }

	// RVA: 0x1A0F1CC Offset: 0x1A0F1CC VA: 0x1A0F1CC
	public Cookie get_Item(int index) { }

	// RVA: 0x1A0F2B8 Offset: 0x1A0F2B8 VA: 0x1A0F2B8
	public void Add(Cookie cookie) { }

	// RVA: 0x1A0F728 Offset: 0x1A0F728 VA: 0x1A0F728
	public void Add(CookieCollection cookies) { }

	// RVA: 0x1A0F9EC Offset: 0x1A0F9EC VA: 0x1A0F9EC Slot: 5
	public int get_Count() { }

	// RVA: 0x1A0FA10 Offset: 0x1A0FA10 VA: 0x1A0FA10 Slot: 6
	public object get_SyncRoot() { }

	// RVA: 0x1A0FA14 Offset: 0x1A0FA14 VA: 0x1A0FA14 Slot: 4
	public void CopyTo(Array array, int index) { }

	// RVA: 0x1A0FA38 Offset: 0x1A0FA38 VA: 0x1A0FA38
	internal DateTime TimeStamp(CookieCollection.Stamp how) { }

	// RVA: 0x1A0FB30 Offset: 0x1A0FB30 VA: 0x1A0FB30
	internal bool get_IsOtherVersionSeen() { }

	// RVA: 0x1A0FB38 Offset: 0x1A0FB38 VA: 0x1A0FB38
	internal int InternalAdd(Cookie cookie, bool isStrict) { }

	// RVA: 0x1A0F3A8 Offset: 0x1A0F3A8 VA: 0x1A0F3A8
	internal int IndexOf(Cookie cookie) { }

	// RVA: 0x1A0FF5C Offset: 0x1A0FF5C VA: 0x1A0FF5C
	internal void RemoveAt(int idx) { }

	// RVA: 0x1A0F98C Offset: 0x1A0F98C VA: 0x1A0F98C Slot: 7
	public IEnumerator GetEnumerator() { }
}

// Namespace: 
