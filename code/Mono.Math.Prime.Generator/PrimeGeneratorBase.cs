// namespace: Mono.Math.Prime.Generator
// kind: class
// source: dump.cs lines 3068-3093

internal abstract class PrimeGeneratorBase // TypeDefIndex: 84
{
	// Properties
	public virtual ConfidenceFactor Confidence { get; }
	public virtual PrimalityTest PrimalityTest { get; }
	public virtual int TrialDivisionBounds { get; }

	// Methods

	// RVA: 0x20FAD14 Offset: 0x20FAD14 VA: 0x20FAD14 Slot: 4
	public virtual ConfidenceFactor get_Confidence() { }

	// RVA: 0x20FAD1C Offset: 0x20FAD1C VA: 0x20FAD1C Slot: 5
	public virtual PrimalityTest get_PrimalityTest() { }

	// RVA: 0x20FAD90 Offset: 0x20FAD90 VA: 0x20FAD90 Slot: 6
	public virtual int get_TrialDivisionBounds() { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract BigInteger GenerateNewPrime(int bits);

	// RVA: 0x20FAD98 Offset: 0x20FAD98 VA: 0x20FAD98
	protected void .ctor() { }
}

// Namespace: Mono.Math.Prime.Generator
