// namespace: Firebase
// kind: class
// source: dump.cs lines 338979-339039

internal class Variant : IDisposable // TypeDefIndex: 5665
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	protected bool swigCMemOwn; // 0x20

	// Methods

	// RVA: 0x282B994 Offset: 0x282B994 VA: 0x282B994
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x282B9F8 Offset: 0x282B9F8 VA: 0x282B9F8
	internal static HandleRef getCPtr(Variant obj) { }

	// RVA: 0x282BA68 Offset: 0x282BA68 VA: 0x282BA68 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x282BAD8 Offset: 0x282BAD8 VA: 0x282BAD8 Slot: 5
	public virtual void Dispose() { }

	// RVA: 0x282BC48 Offset: 0x282BC48 VA: 0x282BC48
	public byte[] blob_as_bytes() { }

	// RVA: 0x282BE24 Offset: 0x282BE24 VA: 0x282BE24
	public Variant.Type type() { }

	// RVA: 0x282BEB8 Offset: 0x282BEB8 VA: 0x282BEB8
	public bool is_string() { }

	// RVA: 0x282BF4C Offset: 0x282BF4C VA: 0x282BF4C
	public bool is_fundamental_type() { }

	// RVA: 0x282BFE0 Offset: 0x282BFE0 VA: 0x282BFE0
	public Variant AsString() { }

	// RVA: 0x282BCFC Offset: 0x282BCFC VA: 0x282BCFC
	public uint blob_size() { }

	// RVA: 0x282C098 Offset: 0x282C098 VA: 0x282C098
	public VariantList vector() { }

	// RVA: 0x282C1B4 Offset: 0x282C1B4 VA: 0x282C1B4
	public VariantVariantMap map() { }

	// RVA: 0x282C2D0 Offset: 0x282C2D0 VA: 0x282C2D0
	public long int64_value() { }

	// RVA: 0x282C364 Offset: 0x282C364 VA: 0x282C364
	public double double_value() { }

	// RVA: 0x282C400 Offset: 0x282C400 VA: 0x282C400
	public bool bool_value() { }

	// RVA: 0x282C494 Offset: 0x282C494 VA: 0x282C494
	public string string_value() { }

	// RVA: 0x282BD90 Offset: 0x282BD90 VA: 0x282BD90
	public IntPtr untyped_mutable_blob_data() { }
}

// Namespace: 
