// namespace: UnityEngine
// kind: class
// source: dump.cs lines 269499-269540

internal static class SpookyHash // TypeDefIndex: 3919
{
	// Fields
	private static readonly bool AllowUnalignedRead; // 0x0

	// Methods

	// RVA: 0x230388C Offset: 0x230388C VA: 0x230388C
	private static bool AttemptDetectAllowUnalignedRead() { }

	// RVA: 0x2303910 Offset: 0x2303910 VA: 0x2303910
	public static void Hash(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	// RVA: 0x2304578 Offset: 0x2304578 VA: 0x2304578
	private static void End(ulong* data, ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	// RVA: 0x2304804 Offset: 0x2304804 VA: 0x2304804
	private static void EndPartial(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	// RVA: 0x2304AA0 Offset: 0x2304AA0 VA: 0x2304AA0
	private static void Rot64(ref ulong x, int k) { }

	// RVA: 0x2303C70 Offset: 0x2303C70 VA: 0x2303C70
	private static void Short(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	// RVA: 0x2304AB4 Offset: 0x2304AB4 VA: 0x2304AB4
	private static void ShortMix(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	// RVA: 0x2304CE0 Offset: 0x2304CE0 VA: 0x2304CE0
	private static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	// RVA: 0x2304080 Offset: 0x2304080 VA: 0x2304080
	private static void Mix(ulong* data, ref ulong s0, ref ulong s1, ref ulong s2, ref ulong s3, ref ulong s4, ref ulong s5, ref ulong s6, ref ulong s7, ref ulong s8, ref ulong s9, ref ulong s10, ref ulong s11) { }

	// RVA: 0x23044E0 Offset: 0x23044E0 VA: 0x23044E0
	private static void memset(void* dst, int value, ulong numberOfBytes) { }

	// RVA: 0x2304EEC Offset: 0x2304EEC VA: 0x2304EEC
	private static void .cctor() { }
}

// Namespace: 
