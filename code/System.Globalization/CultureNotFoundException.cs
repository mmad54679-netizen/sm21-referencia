// namespace: System.Globalization
// kind: class
// source: dump.cs lines 70384-70448

public class CultureNotFoundException : ArgumentException, ISerializable // TypeDefIndex: 695
{
	// Fields
	private string m_invalidCultureName; // 0x90
	private Nullable<int> m_invalidCultureId; // 0x98

	// Properties
	public virtual Nullable<int> InvalidCultureId { get; }
	public virtual string InvalidCultureName { get; }
	private static string DefaultMessage { get; }
	private string FormatedInvalidCultureId { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x1D11FA8 Offset: 0x1D11FA8 VA: 0x1D11FA8
	public void .ctor() { }

	// RVA: 0x1D12020 Offset: 0x1D12020 VA: 0x1D12020
	public void .ctor(string message) { }

	// RVA: 0x1D0F0F8 Offset: 0x1D0F0F8 VA: 0x1D0F0F8
	public void .ctor(string paramName, string message) { }

	// RVA: 0x1D12028 Offset: 0x1D12028 VA: 0x1D12028
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1D12030 Offset: 0x1D12030 VA: 0x1D12030
	public void .ctor(string paramName, int invalidCultureId, string message) { }

	// RVA: 0x1D120C4 Offset: 0x1D120C4 VA: 0x1D120C4
	public void .ctor(string message, int invalidCultureId, Exception innerException) { }

	// RVA: 0x1D12158 Offset: 0x1D12158 VA: 0x1D12158
	public void .ctor(string paramName, string invalidCultureName, string message) { }

	// RVA: 0x1D1218C Offset: 0x1D1218C VA: 0x1D1218C
	public void .ctor(string message, string invalidCultureName, Exception innerException) { }

	// RVA: 0x1D121BC Offset: 0x1D121BC VA: 0x1D121BC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1D12320 Offset: 0x1D12320 VA: 0x1D12320 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1D12488 Offset: 0x1D12488 VA: 0x1D12488 Slot: 13
	public virtual Nullable<int> get_InvalidCultureId() { }

	// RVA: 0x1D12490 Offset: 0x1D12490 VA: 0x1D12490 Slot: 14
	public virtual string get_InvalidCultureName() { }

	// RVA: 0x1D11FD4 Offset: 0x1D11FD4 VA: 0x1D11FD4
	private static string get_DefaultMessage() { }

	// RVA: 0x1D12498 Offset: 0x1D12498 VA: 0x1D12498
	private string get_FormatedInvalidCultureId() { }

	// RVA: 0x1D125A8 Offset: 0x1D125A8 VA: 0x1D125A8 Slot: 5
	public override string get_Message() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90164 Offset: 0xD90164 VA: 0xD90164
[FlagsAttribute] // RVA: 0xD90164 Offset: 0xD90164 VA: 0xD90164
[Serializable]
