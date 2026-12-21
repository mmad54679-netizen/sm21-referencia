// namespace: Mono.Security.X509
// kind: class
// source: dump.cs lines 170798-170832

public sealed class X501 // TypeDefIndex: 1628
{
	// Fields
	private static byte[] countryName; // 0x0
	private static byte[] organizationName; // 0x8
	private static byte[] organizationalUnitName; // 0x10
	private static byte[] commonName; // 0x18
	private static byte[] localityName; // 0x20
	private static byte[] stateOrProvinceName; // 0x28
	private static byte[] streetAddress; // 0x30
	private static byte[] domainComponent; // 0x38
	private static byte[] userid; // 0x40
	private static byte[] email; // 0x48
	private static byte[] dnQualifier; // 0x50
	private static byte[] title; // 0x58
	private static byte[] surname; // 0x60
	private static byte[] givenName; // 0x68
	private static byte[] initial; // 0x70

	// Methods

	// RVA: 0x257B194 Offset: 0x257B194 VA: 0x257B194
	public static string ToString(ASN1 seq) { }

	// RVA: 0x257B99C Offset: 0x257B99C VA: 0x257B99C
	public static string ToString(ASN1 seq, bool reversed, string separator, bool quotes) { }

	// RVA: 0x257B2C8 Offset: 0x257B2C8 VA: 0x257B2C8
	private static void AppendEntry(StringBuilder sb, ASN1 entry, bool quotes) { }

	// RVA: 0x257BB6C Offset: 0x257BB6C VA: 0x257BB6C
	private static void .cctor() { }
}

// Namespace: Mono.Security.X509
