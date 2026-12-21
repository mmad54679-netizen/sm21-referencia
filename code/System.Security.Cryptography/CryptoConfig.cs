// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 86065-86105

public class CryptoConfig // TypeDefIndex: 1041
{
	// Properties
	[MonoLimitationAttribute] // RVA: 0xD9C9A8 Offset: 0xD9C9A8 VA: 0xD9C9A8
	public static bool AllowOnlyFipsAlgorithms { get; }

	// Methods

	// RVA: 0x1ED107C Offset: 0x1ED107C VA: 0x1ED107C
	public static byte[] EncodeOID(string str) { }

	// RVA: 0x1ED147C Offset: 0x1ED147C VA: 0x1ED147C
	private static byte[] EncodeLongNumber(long x) { }

	// RVA: 0x1ED1624 Offset: 0x1ED1624 VA: 0x1ED1624
	public static bool get_AllowOnlyFipsAlgorithms() { }

	// RVA: 0x1ED162C Offset: 0x1ED162C VA: 0x1ED162C
	public static void AddAlgorithm(Type algorithm, string[] names) { }

	// RVA: 0x1ED168C Offset: 0x1ED168C VA: 0x1ED168C
	public static void AddOID(string oid, string[] names) { }

	// RVA: 0x1ED078C Offset: 0x1ED078C VA: 0x1ED078C
	public static object CreateFromName(string name) { }

	// RVA: 0x1ED16EC Offset: 0x1ED16EC VA: 0x1ED16EC
	public static object CreateFromName(string name, object[] args) { }

	// RVA: 0x1ED2AA4 Offset: 0x1ED2AA4 VA: 0x1ED2AA4
	internal static string MapNameToOID(string name, object arg) { }

	// RVA: 0x1ED2AA8 Offset: 0x1ED2AA8 VA: 0x1ED2AA8
	public static string MapNameToOID(string name) { }

	// RVA: 0x1ED30A4 Offset: 0x1ED30A4 VA: 0x1ED30A4
	public void .ctor() { }
}

// Namespace: System.Security.Cryptography
[ComVisibleAttribute] // RVA: 0xD916C8 Offset: 0xD916C8 VA: 0xD916C8
