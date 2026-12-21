// namespace: (global)
// kind: class
// source: dump.cs lines 172621-172649

public sealed class BigInteger.ModulusRing // TypeDefIndex: 1673
{
	// Fields
	private BigInteger mod; // 0x10
	private BigInteger constant; // 0x18

	// Methods

	// RVA: 0x2567D44 Offset: 0x2567D44 VA: 0x2567D44
	public void .ctor(BigInteger modulus) { }

	// RVA: 0x2568040 Offset: 0x2568040 VA: 0x2568040
	public void BarrettReduction(BigInteger x) { }

	// RVA: 0x25682B0 Offset: 0x25682B0 VA: 0x25682B0
	public BigInteger Multiply(BigInteger a, BigInteger b) { }

	// RVA: 0x2567E30 Offset: 0x2567E30 VA: 0x2567E30
	public BigInteger Difference(BigInteger a, BigInteger b) { }

	// RVA: 0x2568480 Offset: 0x2568480 VA: 0x2568480
	public BigInteger Pow(BigInteger a, BigInteger k) { }

	[CLSCompliantAttribute] // RVA: 0xD9D500 Offset: 0xD9D500 VA: 0xD9D500
	// RVA: 0x256859C Offset: 0x256859C VA: 0x256859C
	public BigInteger Pow(uint b, BigInteger exp) { }
}

// Namespace: 
