// namespace: Firebase
// kind: class
// source: dump.cs lines 339866-339949

internal class CharVector : IDisposable, IEnumerable, IList<byte>, ICollection<byte>, IEnumerable<byte> // TypeDefIndex: 5689
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public bool IsReadOnly { get; }
	public byte Item { get; set; }
	public int Count { get; }

	// Methods

	// RVA: 0x2821100 Offset: 0x2821100 VA: 0x2821100
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x2821164 Offset: 0x2821164 VA: 0x2821164 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x28211D8 Offset: 0x28211D8 VA: 0x28211D8 Slot: 19
	public virtual void Dispose() { }

	// RVA: 0x2821348 Offset: 0x2821348 VA: 0x2821348 Slot: 12
	public bool get_IsReadOnly() { }

	// RVA: 0x2821350 Offset: 0x2821350 VA: 0x2821350 Slot: 6
	public byte get_Item(int index) { }

	// RVA: 0x28213F8 Offset: 0x28213F8 VA: 0x28213F8 Slot: 7
	public void set_Item(int index, byte value) { }

	// RVA: 0x28214A0 Offset: 0x28214A0 VA: 0x28214A0 Slot: 11
	public int get_Count() { }

	// RVA: 0x2821538 Offset: 0x2821538 VA: 0x2821538
	public void CopyTo(byte[] array) { }

	// RVA: 0x2821784 Offset: 0x2821784 VA: 0x2821784 Slot: 16
	public void CopyTo(byte[] array, int arrayIndex) { }

	// RVA: 0x2821570 Offset: 0x2821570 VA: 0x2821570
	public void CopyTo(int index, byte[] array, int arrayIndex, int count) { }

	// RVA: 0x282186C Offset: 0x282186C VA: 0x282186C Slot: 18
	private IEnumerator<byte> System.Collections.Generic.IEnumerable<byte>.GetEnumerator() { }

	// RVA: 0x2821918 Offset: 0x2821918 VA: 0x2821918 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x2821978 Offset: 0x2821978 VA: 0x2821978 Slot: 14
	public void Clear() { }

	// RVA: 0x2821A04 Offset: 0x2821A04 VA: 0x2821A04 Slot: 13
	public void Add(byte x) { }

	// RVA: 0x28214A4 Offset: 0x28214A4 VA: 0x28214A4
	private uint size() { }

	// RVA: 0x28217C8 Offset: 0x28217C8 VA: 0x28217C8
	private byte getitemcopy(int index) { }

	// RVA: 0x2821354 Offset: 0x2821354 VA: 0x2821354
	private byte getitem(int index) { }

	// RVA: 0x28213FC Offset: 0x28213FC VA: 0x28213FC
	private void setitem(int index, byte val) { }

	// RVA: 0x2821AA0 Offset: 0x2821AA0 VA: 0x2821AA0 Slot: 9
	public void Insert(int index, byte x) { }

	// RVA: 0x2821B44 Offset: 0x2821B44 VA: 0x2821B44 Slot: 10
	public void RemoveAt(int index) { }

	// RVA: 0x2821BE0 Offset: 0x2821BE0 VA: 0x2821BE0 Slot: 15
	public bool Contains(byte value) { }

	// RVA: 0x2821C84 Offset: 0x2821C84 VA: 0x2821C84 Slot: 8
	public int IndexOf(byte value) { }

	// RVA: 0x2821D28 Offset: 0x2821D28 VA: 0x2821D28 Slot: 17
	public bool Remove(byte value) { }
}

// Namespace: 
