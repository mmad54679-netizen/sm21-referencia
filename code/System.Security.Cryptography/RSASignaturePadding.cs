// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 82817-82868

public sealed class RSASignaturePadding : IEquatable<RSASignaturePadding> // TypeDefIndex: 956
{
	// Fields
	private static readonly RSASignaturePadding s_pkcs1; // 0x0
	private static readonly RSASignaturePadding s_pss; // 0x8
	private readonly RSASignaturePaddingMode _mode; // 0x10

	// Properties
	public static RSASignaturePadding Pkcs1 { get; }
	public static RSASignaturePadding Pss { get; }
	public RSASignaturePaddingMode Mode { get; }

	// Methods

	// RVA: 0x2493690 Offset: 0x2493690 VA: 0x2493690
	private void .ctor(RSASignaturePaddingMode mode) { }

	// RVA: 0x24936BC Offset: 0x24936BC VA: 0x24936BC
	public static RSASignaturePadding get_Pkcs1() { }

	// RVA: 0x2493724 Offset: 0x2493724 VA: 0x2493724
	public static RSASignaturePadding get_Pss() { }

	// RVA: 0x249378C Offset: 0x249378C VA: 0x249378C
	public RSASignaturePaddingMode get_Mode() { }

	// RVA: 0x2493794 Offset: 0x2493794 VA: 0x2493794 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x24937C0 Offset: 0x24937C0 VA: 0x24937C0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2493834 Offset: 0x2493834 VA: 0x2493834 Slot: 4
	public bool Equals(RSASignaturePadding other) { }

	// RVA: 0x248D1F4 Offset: 0x248D1F4 VA: 0x248D1F4
	public static bool op_Equality(RSASignaturePadding left, RSASignaturePadding right) { }

	// RVA: 0x248EF18 Offset: 0x248EF18 VA: 0x248EF18
	public static bool op_Inequality(RSASignaturePadding left, RSASignaturePadding right) { }

	// RVA: 0x24938D0 Offset: 0x24938D0 VA: 0x24938D0 Slot: 3
	public override string ToString() { }

	// RVA: 0x249395C Offset: 0x249395C VA: 0x249395C
	private static void .cctor() { }

	// RVA: 0x24939EC Offset: 0x24939EC VA: 0x24939EC
	internal void .ctor() { }
}

// Namespace: System.Security.Cryptography
