// namespace: System.Net
// kind: interface
// source: dump.cs lines 220719-220737

public interface IWebProxy // TypeDefIndex: 2884
{
	// Properties
	public abstract ICredentials Credentials { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Uri GetProxy(Uri destination);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool IsBypassed(Uri host);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract ICredentials get_Credentials();
}

// Namespace: System.Net
[Serializable]
