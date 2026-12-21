// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 83233-83266

public class CryptographicException : SystemException // TypeDefIndex: 970
{
	// Fields
	private const int FORMAT_MESSAGE_IGNORE_INSERTS = 512;
	private const int FORMAT_MESSAGE_FROM_SYSTEM = 4096;
	private const int FORMAT_MESSAGE_ARGUMENT_ARRAY = 8192;

	// Methods

	// RVA: 0x22CC620 Offset: 0x22CC620 VA: 0x22CC620
	public void .ctor() { }

	// RVA: 0x22CC694 Offset: 0x22CC694 VA: 0x22CC694
	public void .ctor(string message) { }

	// RVA: 0x22CC6C8 Offset: 0x22CC6C8 VA: 0x22CC6C8
	public void .ctor(string format, string insert) { }

	// RVA: 0x22CC770 Offset: 0x22CC770 VA: 0x22CC770
	public void .ctor(string message, Exception inner) { }

	// RVA: 0x22CC7A4 Offset: 0x22CC7A4 VA: 0x22CC7A4
	public void .ctor(int hr) { }

	// RVA: 0x22CC80C Offset: 0x22CC80C VA: 0x22CC80C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x22CC814 Offset: 0x22CC814 VA: 0x22CC814
	private static void ThrowCryptographicException(int hr) { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD9120C Offset: 0xD9120C VA: 0xD9120C
[Serializable]
