// namespace: Mono.Math.Prime.Generator
// kind: class
// source: dump.cs lines 172741-172766

public abstract class PrimeGeneratorBase // TypeDefIndex: 1678
{
	// Properties
	public virtual ConfidenceFactor Confidence { get; }
	public virtual PrimalityTest PrimalityTest { get; }
	public virtual int TrialDivisionBounds { get; }

	// Methods

	// RVA: 0x2568614 Offset: 0x2568614 VA: 0x2568614 Slot: 4
	public virtual ConfidenceFactor get_Confidence() { }

	// RVA: 0x256861C Offset: 0x256861C VA: 0x256861C Slot: 5
	public virtual PrimalityTest get_PrimalityTest() { }

	// RVA: 0x2568690 Offset: 0x2568690 VA: 0x2568690 Slot: 6
	public virtual int get_TrialDivisionBounds() { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract BigInteger GenerateNewPrime(int bits);

	// RVA: 0x2568698 Offset: 0x2568698 VA: 0x2568698
	protected void .ctor() { }
}

// Namespace: Mono.Math.Prime.Generator
