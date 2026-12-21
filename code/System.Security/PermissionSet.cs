// namespace: System.Security
// kind: class
// source: dump.cs lines 81600-81672

public class PermissionSet : ISecurityEncodable, ICollection, IEnumerable, IDeserializationCallback // TypeDefIndex: 915
{
	// Fields
	private static object[] psUnrestricted; // 0x0
	private PermissionState state; // 0x10
	private ArrayList list; // 0x18
	private bool _declsec; // 0x20
	private bool[] _ignored; // 0x28
	private static object[] action; // 0x8

	// Properties
	public virtual int Count { get; }
	public virtual object SyncRoot { get; }

	// Methods

	// RVA: 0x2074B38 Offset: 0x2074B38 VA: 0x2074B38
	internal void .ctor() { }

	// RVA: 0x2074C38 Offset: 0x2074C38 VA: 0x2074C38
	public void .ctor(PermissionState state) { }

	// RVA: 0x20755C4 Offset: 0x20755C4 VA: 0x20755C4
	internal void .ctor(IPermission perm) { }

	// RVA: 0x2075614 Offset: 0x2075614 VA: 0x2075614 Slot: 10
	public virtual void CopyTo(Array array, int index) { }

	// RVA: 0x207579C Offset: 0x207579C VA: 0x207579C Slot: 11
	public void Demand() { }

	// RVA: 0x2075D1C Offset: 0x2075D1C VA: 0x2075D1C
	internal void CasOnlyDemand(int skip) { }

	// RVA: 0x2075D9C Offset: 0x2075D9C VA: 0x2075D9C Slot: 8
	public IEnumerator GetEnumerator() { }

	// RVA: 0x20759C0 Offset: 0x20759C0 VA: 0x20759C0
	public bool IsEmpty() { }

	// RVA: 0x2075D04 Offset: 0x2075D04 VA: 0x2075D04
	public bool IsUnrestricted() { }

	// RVA: 0x2075DC0 Offset: 0x2075DC0 VA: 0x2075DC0 Slot: 3
	public override string ToString() { }

	// RVA: 0x2074DD8 Offset: 0x2074DD8 VA: 0x2074DD8 Slot: 12
	public virtual SecurityElement ToXml() { }

	// RVA: 0x2075EC4 Offset: 0x2075EC4 VA: 0x2075EC4 Slot: 13
	public virtual int get_Count() { }

	// RVA: 0x2075EE8 Offset: 0x2075EE8 VA: 0x2075EE8 Slot: 14
	public virtual object get_SyncRoot() { }

	[MonoTODOAttribute] // RVA: 0xD9A604 Offset: 0xD9A604 VA: 0xD9A604
	// RVA: 0x2075EEC Offset: 0x2075EEC VA: 0x2075EEC Slot: 9
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	[ComVisibleAttribute] // RVA: 0xD9A63C Offset: 0xD9A63C VA: 0xD9A63C
	// RVA: 0x2075380 Offset: 0x2075380 VA: 0x2075380 Slot: 0
	public override bool Equals(object obj) { }

	[ComVisibleAttribute] // RVA: 0xD9A650 Offset: 0xD9A650 VA: 0xD9A650
	// RVA: 0x2075570 Offset: 0x2075570 VA: 0x2075570 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2075EF0 Offset: 0x2075EF0 VA: 0x2075EF0
	private static void .cctor() { }
}

// Namespace: System.Security
[MonoTODOAttribute] // RVA: 0xD90D4C Offset: 0xD90D4C VA: 0xD90D4C
