// namespace: Obi
// kind: interface
// source: dump.cs lines 404905-404913

public interface IBendTwistConstraintsBatchImpl : IConstraintsBatchImpl // TypeDefIndex: 7462
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void SetBendTwistConstraints(ObiNativeIntList orientationIndices, ObiNativeQuaternionList restDarboux, ObiNativeVector3List stiffnesses, ObiNativeFloatList lambdas, int count);
}

// Namespace: Obi
