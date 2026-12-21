// namespace: System.Security.Cryptography
// kind: struct
// source: dump.cs lines 82674-82729

public struct HashAlgorithmName : IEquatable<HashAlgorithmName> // TypeDefIndex: 953
{
	// Fields
	private readonly string _name; // 0x0

	// Properties
	public static HashAlgorithmName MD5 { get; }
	public static HashAlgorithmName SHA1 { get; }
	public static HashAlgorithmName SHA256 { get; }
	public static HashAlgorithmName SHA384 { get; }
	public static HashAlgorithmName SHA512 { get; }
	public string Name { get; }

	// Methods

	// RVA: 0x22D4940 Offset: 0x22D4940 VA: 0x22D4940
	public static HashAlgorithmName get_MD5() { }

	// RVA: 0x22D14E8 Offset: 0x22D14E8 VA: 0x22D14E8
	public static HashAlgorithmName get_SHA1() { }

	// RVA: 0x22D4988 Offset: 0x22D4988 VA: 0x22D4988
	public static HashAlgorithmName get_SHA256() { }

	// RVA: 0x22D49D0 Offset: 0x22D49D0 VA: 0x22D49D0
	public static HashAlgorithmName get_SHA384() { }

	// RVA: 0x22D4A18 Offset: 0x22D4A18 VA: 0x22D4A18
	public static HashAlgorithmName get_SHA512() { }

	// RVA: 0xF53C4C Offset: 0xF53C4C VA: 0xF53C4C
	public void .ctor(string name) { }

	// RVA: 0xF53C54 Offset: 0xF53C54 VA: 0xF53C54
	public string get_Name() { }

	// RVA: 0xF53C5C Offset: 0xF53C5C VA: 0xF53C5C Slot: 3
	public override string ToString() { }

	// RVA: 0xF53CB8 Offset: 0xF53CB8 VA: 0xF53CB8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF53CC0 Offset: 0xF53CC0 VA: 0xF53CC0 Slot: 4
	public bool Equals(HashAlgorithmName other) { }

	// RVA: 0xF53CCC Offset: 0xF53CCC VA: 0xF53CCC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22D4B80 Offset: 0x22D4B80 VA: 0x22D4B80
	public static bool op_Equality(HashAlgorithmName left, HashAlgorithmName right) { }

	// RVA: 0x22D1530 Offset: 0x22D1530 VA: 0x22D1530
	public static bool op_Inequality(HashAlgorithmName left, HashAlgorithmName right) { }
}

// Namespace: System.Security.Cryptography
