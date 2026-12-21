// namespace: System.Text
// kind: class
// source: dump.cs lines 60223-60248

public abstract class EncodingProvider // TypeDefIndex: 461
{
	// Fields
	private static object s_InternalSyncObject; // 0x0
	private static EncodingProvider[] s_providers; // 0x8

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public abstract Encoding GetEncoding(string name);

	// RVA: -1 Offset: -1 Slot: 5
	public abstract Encoding GetEncoding(int codepage);

	// RVA: 0x237BFA0 Offset: 0x237BFA0 VA: 0x237BFA0
	internal static Encoding GetEncodingFromProvider(int codepage) { }

	// RVA: 0x237CBDC Offset: 0x237CBDC VA: 0x237CBDC
	internal static Encoding GetEncodingFromProvider(string encodingName) { }

	// RVA: 0x2380D60 Offset: 0x2380D60 VA: 0x2380D60
	private static void .cctor() { }
}

// Namespace: System.Text
[Serializable]
