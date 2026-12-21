// namespace: Cinemachine.Utility
// kind: class
// source: dump.cs lines 361287-361312

public static class Damper // TypeDefIndex: 6292
{
	// Fields
	private const float Epsilon = 0.0001;
	public const float kNegligibleResidual = 0.01;
	private const float kLogNegligibleResidual = -4.6051702;

	// Methods

	// RVA: 0x27F4508 Offset: 0x27F4508 VA: 0x27F4508
	private static float DecayConstant(float time, float residual) { }

	// RVA: 0x27F4584 Offset: 0x27F4584 VA: 0x27F4584
	private static float DecayedRemainder(float initial, float decayConstant, float deltaTime) { }

	// RVA: 0x27ECC0C Offset: 0x27ECC0C VA: 0x27ECC0C
	public static float Damp(float initial, float dampTime, float deltaTime) { }

	// RVA: 0x27ECDDC Offset: 0x27ECDDC VA: 0x27ECDDC
	public static Vector3 Damp(Vector3 initial, Vector3 dampTime, float deltaTime) { }

	// RVA: 0x27F4608 Offset: 0x27F4608 VA: 0x27F4608
	public static Vector3 Damp(Vector3 initial, float dampTime, float deltaTime) { }
}

// Namespace: Cinemachine.Utility
