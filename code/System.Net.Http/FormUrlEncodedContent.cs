// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 333692-333706

public class FormUrlEncodedContent : ByteArrayContent // TypeDefIndex: 5528
{
	// Methods

	// RVA: 0x1C0B30C Offset: 0x1C0B30C VA: 0x1C0B30C
	public void .ctor(IEnumerable<KeyValuePair<string, string>> nameValueCollection) { }

	// RVA: 0x1C0B3C0 Offset: 0x1C0B3C0 VA: 0x1C0B3C0
	private static byte[] EncodeContent(IEnumerable<KeyValuePair<string, string>> nameValueCollection) { }

	// RVA: 0x1C0B830 Offset: 0x1C0B830 VA: 0x1C0B830
	private static byte[] SerializeValue(string value) { }
}

// Namespace: System.Net.Http
