// namespace: UnityEngine.Networking
// kind: class
// source: dump.cs lines 292046-292106

public class DownloadHandler : IDisposable // TypeDefIndex: 4585
{
	// Fields
	[VisibleToOtherModulesAttribute] // RVA: 0xDD623C Offset: 0xDD623C VA: 0xDD623C
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public byte[] data { get; }
	public string text { get; }

	// Methods

	[NativeMethodAttribute] // RVA: 0xDD6558 Offset: 0xDD6558 VA: 0xDD6558
	// RVA: 0x2B6F218 Offset: 0x2B6F218 VA: 0x2B6F218
	private void Release() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDD658C Offset: 0xDD658C VA: 0xDD658C
	// RVA: 0x2B6F258 Offset: 0x2B6F258 VA: 0x2B6F258
	internal void .ctor() { }

	// RVA: 0x2B6F260 Offset: 0x2B6F260 VA: 0x2B6F260 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2B6F2C8 Offset: 0x2B6F2C8 VA: 0x2B6F2C8 Slot: 4
	public void Dispose() { }

	// RVA: 0x2B6F348 Offset: 0x2B6F348 VA: 0x2B6F348
	public byte[] get_data() { }

	// RVA: 0x2B6F354 Offset: 0x2B6F354 VA: 0x2B6F354
	public string get_text() { }

	// RVA: 0x2B6F360 Offset: 0x2B6F360 VA: 0x2B6F360 Slot: 5
	protected virtual byte[] GetData() { }

	// RVA: 0x2B6F368 Offset: 0x2B6F368 VA: 0x2B6F368 Slot: 6
	protected virtual string GetText() { }

	// RVA: 0x2B6F408 Offset: 0x2B6F408 VA: 0x2B6F408
	private Encoding GetTextEncoder() { }

	// RVA: 0x2B6F674 Offset: 0x2B6F674 VA: 0x2B6F674
	private string GetContentType() { }

	// RVA: -1 Offset: -1
	protected static T GetCheckedDownloader<T>(UnityWebRequest www) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x172458C Offset: 0x172458C VA: 0x172458C
	|-DownloadHandler.GetCheckedDownloader<DownloadHandlerTexture>
	|-DownloadHandler.GetCheckedDownloader<object>
	*/

	[VisibleToOtherModulesAttribute] // RVA: 0xDD659C Offset: 0xDD659C VA: 0xDD659C
	[NativeThrowsAttribute] // RVA: 0xDD659C Offset: 0xDD659C VA: 0xDD659C
	// RVA: 0x2B6F6B4 Offset: 0x2B6F6B4 VA: 0x2B6F6B4
	internal static byte[] InternalGetByteArray(DownloadHandler dh) { }
}

// Namespace: UnityEngine.Networking
[NativeHeaderAttribute] // RVA: 0xDD60A4 Offset: 0xDD60A4 VA: 0xDD60A4
