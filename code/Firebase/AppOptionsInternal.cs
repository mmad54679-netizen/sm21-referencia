// namespace: Firebase
// kind: class
// source: dump.cs lines 339593-339650

internal sealed class AppOptionsInternal : IDisposable // TypeDefIndex: 5679
{
	// Fields
	private HandleRef swigCPtr; // 0x10
	private bool swigCMemOwn; // 0x20

	// Properties
	public Uri DatabaseUrl { set; }
	public string AppId { set; }
	public string ApiKey { set; }
	public string MessageSenderId { set; }
	public string StorageBucket { set; }
	public string ProjectId { set; }
	public string PackageName { set; }

	// Methods

	// RVA: 0x281AF2C Offset: 0x281AF2C VA: 0x281AF2C
	internal void .ctor(IntPtr cPtr, bool cMemoryOwn) { }

	// RVA: 0x281AA78 Offset: 0x281AA78 VA: 0x281AA78
	internal void .ctor() { }

	// RVA: 0x281B168 Offset: 0x281B168 VA: 0x281B168
	internal static HandleRef getCPtr(AppOptionsInternal obj) { }

	// RVA: 0x281B1D8 Offset: 0x281B1D8 VA: 0x281B1D8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x281B240 Offset: 0x281B240 VA: 0x281B240 Slot: 4
	public void Dispose() { }

	// RVA: 0x281AB08 Offset: 0x281AB08 VA: 0x281AB08
	public void set_DatabaseUrl(Uri value) { }

	// RVA: 0x281B4D4 Offset: 0x281B4D4 VA: 0x281B4D4
	internal void SetDatabaseUrlInternal(string url) { }

	// RVA: 0x281AB84 Offset: 0x281AB84 VA: 0x281AB84
	public void set_AppId(string value) { }

	// RVA: 0x281AC20 Offset: 0x281AC20 VA: 0x281AC20
	public void set_ApiKey(string value) { }

	// RVA: 0x281ACBC Offset: 0x281ACBC VA: 0x281ACBC
	public void set_MessageSenderId(string value) { }

	// RVA: 0x281AD58 Offset: 0x281AD58 VA: 0x281AD58
	public void set_StorageBucket(string value) { }

	// RVA: 0x281ADF4 Offset: 0x281ADF4 VA: 0x281ADF4
	public void set_ProjectId(string value) { }

	// RVA: 0x281AE90 Offset: 0x281AE90 VA: 0x281AE90
	public void set_PackageName(string value) { }
}

// Namespace: Firebase
