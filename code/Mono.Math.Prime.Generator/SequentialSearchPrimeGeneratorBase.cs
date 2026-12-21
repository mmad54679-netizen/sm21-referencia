// namespace: Mono.Math.Prime.Generator
// kind: class
// source: dump.cs lines 3094-3114

internal class SequentialSearchPrimeGeneratorBase : PrimeGeneratorBase // TypeDefIndex: 85
{
	// Methods

	// RVA: 0x20FADA0 Offset: 0x20FADA0 VA: 0x20FADA0 Slot: 8
	protected virtual BigInteger GenerateSearchBase(int bits, object context) { }

	// RVA: 0x20FAE24 Offset: 0x20FAE24 VA: 0x20FAE24 Slot: 7
	public override BigInteger GenerateNewPrime(int bits) { }

	// RVA: 0x20FAE34 Offset: 0x20FAE34 VA: 0x20FAE34 Slot: 9
	public virtual BigInteger GenerateNewPrime(int bits, object context) { }

	// RVA: 0x20FB548 Offset: 0x20FB548 VA: 0x20FB548 Slot: 10
	protected virtual bool IsPrimeAcceptable(BigInteger bi, object context) { }

	// RVA: 0x20F9EA4 Offset: 0x20F9EA4 VA: 0x20F9EA4
	public void .ctor() { }
}

// Namespace: Microsoft.Win32
