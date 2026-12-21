// namespace: System.Security.Cryptography
// kind: class
// source: dump.cs lines 228741-228780

internal class AesTransform : SymmetricTransform // TypeDefIndex: 3086
{
	// Fields
	private uint[] expandedKey; // 0x58
	private int Nk; // 0x60
	private int Nr; // 0x64
	private static readonly uint[] Rcon; // 0x0
	private static readonly byte[] SBox; // 0x8
	private static readonly byte[] iSBox; // 0x10
	private static readonly uint[] T0; // 0x18
	private static readonly uint[] T1; // 0x20
	private static readonly uint[] T2; // 0x28
	private static readonly uint[] T3; // 0x30
	private static readonly uint[] iT0; // 0x38
	private static readonly uint[] iT1; // 0x40
	private static readonly uint[] iT2; // 0x48
	private static readonly uint[] iT3; // 0x50

	// Methods

	// RVA: 0x2B384D0 Offset: 0x2B384D0 VA: 0x2B384D0
	public void .ctor(Aes algo, bool encryption, byte[] key, byte[] iv) { }

	// RVA: 0x2B39734 Offset: 0x2B39734 VA: 0x2B39734 Slot: 17
	protected override void ECB(byte[] input, byte[] output) { }

	// RVA: 0x2B39658 Offset: 0x2B39658 VA: 0x2B39658
	private uint SubByte(uint a) { }

	// RVA: 0x2B39748 Offset: 0x2B39748 VA: 0x2B39748
	private void Encrypt128(byte[] indata, byte[] outdata, uint[] ekey) { }

	// RVA: 0x2B3B560 Offset: 0x2B3B560 VA: 0x2B3B560
	private void Decrypt128(byte[] indata, byte[] outdata, uint[] ekey) { }

	// RVA: 0x2B3D370 Offset: 0x2B3D370 VA: 0x2B3D370
	private static void .cctor() { }
}

// Namespace: System.Linq
