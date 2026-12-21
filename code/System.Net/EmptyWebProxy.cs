// namespace: System.Net
// kind: class
// source: dump.cs lines 219849-219872

internal sealed class EmptyWebProxy : IWebProxy // TypeDefIndex: 2864
{
	// Fields
	private ICredentials m_credentials; // 0x10

	// Properties
	public ICredentials Credentials { get; }

	// Methods

	// RVA: 0x1A17330 Offset: 0x1A17330 VA: 0x1A17330
	public void .ctor() { }

	// RVA: 0x1A17338 Offset: 0x1A17338 VA: 0x1A17338 Slot: 4
	public Uri GetProxy(Uri uri) { }

	// RVA: 0x1A17340 Offset: 0x1A17340 VA: 0x1A17340 Slot: 5
	public bool IsBypassed(Uri uri) { }

	// RVA: 0x1A17348 Offset: 0x1A17348 VA: 0x1A17348 Slot: 6
	public ICredentials get_Credentials() { }
}

// Namespace: System.Net
