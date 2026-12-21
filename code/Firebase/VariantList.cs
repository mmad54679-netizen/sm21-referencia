// namespace: Firebase
// kind: class
// source: dump.cs lines 339058-339101

internal class VariantList : IDisposable, IEnumerable, IEnumerable<Variant> // TypeDefIndex: 5667
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Properties
	public Variant Item { get; }
	public int Count { get; }

	// Methods

	// RVA: 0x282C150 Offset: 0x282C150 VA: 0x282C150
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x282D028 Offset: 0x282D028 VA: 0x282D028 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x282D098 Offset: 0x282D098 VA: 0x282D098 Slot: 7
	public virtual void Dispose() { }

	// RVA: 0x282D208 Offset: 0x282D208 VA: 0x282D208
	public Variant get_Item(int index) { }

	// RVA: 0x282D2D4 Offset: 0x282D2D4 VA: 0x282D2D4
	public int get_Count() { }

	// RVA: 0x282D36C Offset: 0x282D36C VA: 0x282D36C Slot: 6
	private IEnumerator<Variant> System.Collections.Generic.IEnumerable<Firebase.Variant>.GetEnumerator() { }

	// RVA: 0x282D418 Offset: 0x282D418 VA: 0x282D418 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x282C940 Offset: 0x282C940 VA: 0x282C940
	public VariantList.VariantListEnumerator GetEnumerator() { }

	// RVA: 0x282D2D8 Offset: 0x282D2D8 VA: 0x282D2D8
	private uint size() { }

	// RVA: 0x282D20C Offset: 0x282D20C VA: 0x282D20C
	private Variant getitem(int index) { }
}

// Namespace: 
