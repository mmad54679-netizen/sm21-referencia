// namespace: Mono.Math.Prime.Generator
// kind: class
// source: dump.cs lines 172767-172788

public class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase // TypeDefIndex: 1679
{
	// Methods

	// RVA: 0x25686A0 Offset: 0x25686A0 VA: 0x25686A0 Slot: 8
	protected virtual BigInteger GenerateSearchBase(int bits, object context) { }

	// RVA: 0x2568724 Offset: 0x2568724 VA: 0x2568724 Slot: 7
	public override BigInteger GenerateNewPrime(int bits) { }

	// RVA: 0x2568734 Offset: 0x2568734 VA: 0x2568734 Slot: 9
	public virtual BigInteger GenerateNewPrime(int bits, object context) { }

	// RVA: 0x2568E48 Offset: 0x2568E48 VA: 0x2568E48 Slot: 10
	protected virtual bool IsPrimeAcceptable(BigInteger bi, object context) { }

	// RVA: 0x256759C Offset: 0x256759C VA: 0x256759C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD9D19C Offset: 0xD9D19C VA: 0xD9D19C
