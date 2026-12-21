// namespace: System.Xml
// kind: class
// source: dump.cs lines 189741-189772

public class XmlUrlResolver : XmlResolver // TypeDefIndex: 2018
{
	// Fields
	private static object s_DownloadManager; // 0x0
	private ICredentials _credentials; // 0x10
	private IWebProxy _proxy; // 0x18
	private RequestCachePolicy _cachePolicy; // 0x20

	// Properties
	private static XmlDownloadManager DownloadManager { get; }

	// Methods

	// RVA: 0x18C5330 Offset: 0x18C5330 VA: 0x18C5330
	private static XmlDownloadManager get_DownloadManager() { }

	// RVA: 0x18C5400 Offset: 0x18C5400 VA: 0x18C5400
	public void .ctor() { }

	// RVA: 0x18C5408 Offset: 0x18C5408 VA: 0x18C5408 Slot: 4
	public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	// RVA: 0x18C558C Offset: 0x18C558C VA: 0x18C558C Slot: 5
	public override Uri ResolveUri(Uri baseUri, string relativeUri) { }

	[AsyncStateMachineAttribute] // RVA: 0xD9E67C Offset: 0xD9E67C VA: 0xD9E67C
	// RVA: 0x18C5594 Offset: 0x18C5594 VA: 0x18C5594 Slot: 7
	public override Task<object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD9DA94 Offset: 0xD9DA94 VA: 0xD9DA94
