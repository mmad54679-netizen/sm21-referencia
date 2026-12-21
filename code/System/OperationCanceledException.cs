// namespace: System
// kind: class
// source: dump.cs lines 50332-50363

public class OperationCanceledException : SystemException // TypeDefIndex: 282
{
	// Fields
	private CancellationToken _cancellationToken; // 0x88

	// Properties
	public CancellationToken CancellationToken { get; set; }

	// Methods

	// RVA: 0x1FE45B4 Offset: 0x1FE45B4 VA: 0x1FE45B4
	public CancellationToken get_CancellationToken() { }

	// RVA: 0x1FE45BC Offset: 0x1FE45BC VA: 0x1FE45BC
	private void set_CancellationToken(CancellationToken value) { }

	// RVA: 0x1FE45C4 Offset: 0x1FE45C4 VA: 0x1FE45C4
	public void .ctor() { }

	// RVA: 0x1FE4638 Offset: 0x1FE4638 VA: 0x1FE4638
	public void .ctor(string message) { }

	// RVA: 0x1FE466C Offset: 0x1FE466C VA: 0x1FE466C
	public void .ctor(string message, CancellationToken token) { }

	// RVA: 0x1FE46AC Offset: 0x1FE46AC VA: 0x1FE46AC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E044 Offset: 0xD8E044 VA: 0xD8E044
[Serializable]
