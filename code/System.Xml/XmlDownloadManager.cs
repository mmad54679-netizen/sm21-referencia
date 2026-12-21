// namespace: System.Xml
// kind: class
// source: dump.cs lines 188946-188974

internal class XmlDownloadManager // TypeDefIndex: 1990
{
	// Fields
	private Hashtable connections; // 0x10

	// Methods

	// RVA: 0x1C3B174 Offset: 0x1C3B174 VA: 0x1C3B174
	internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	// RVA: 0x1C3B270 Offset: 0x1C3B270 VA: 0x1C3B270
	private Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	// RVA: 0x1C3B69C Offset: 0x1C3B69C VA: 0x1C3B69C
	internal void Remove(string host) { }

	// RVA: 0x1C3B7D8 Offset: 0x1C3B7D8 VA: 0x1C3B7D8
	internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[AsyncStateMachineAttribute] // RVA: 0xD9E608 Offset: 0xD9E608 VA: 0xD9E608
	// RVA: 0x1C3B91C Offset: 0x1C3B91C VA: 0x1C3B91C
	private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	// RVA: 0x1C3BA54 Offset: 0x1C3BA54 VA: 0x1C3BA54
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD9DA74 Offset: 0xD9DA74 VA: 0xD9DA74
