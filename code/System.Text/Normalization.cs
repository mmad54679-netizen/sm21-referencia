// namespace: System.Text
// kind: class
// source: dump.cs lines 61190-61274

internal class Normalization // TypeDefIndex: 478
{
	// Fields
	private static byte* props; // 0x0
	private static int* mappedChars; // 0x8
	private static short* charMapIndex; // 0x10
	private static short* helperIndex; // 0x18
	private static ushort* mapIdxToComposite; // 0x20
	private static byte* combiningClass; // 0x28
	private static object forLock; // 0x30
	public static readonly bool isReady; // 0x38

	// Methods

	// RVA: 0x238238C Offset: 0x238238C VA: 0x238238C
	private static uint PropValue(int cp) { }

	// RVA: 0x238242C Offset: 0x238242C VA: 0x238242C
	private static int CharMapIdx(int cp) { }

	// RVA: 0x23824CC Offset: 0x23824CC VA: 0x23824CC
	private static byte GetCombiningClass(int c) { }

	// RVA: 0x2382588 Offset: 0x2382588 VA: 0x2382588
	private static int GetPrimaryCompositeFromMapIndex(int src) { }

	// RVA: 0x2382644 Offset: 0x2382644 VA: 0x2382644
	private static int GetPrimaryCompositeHelperIndex(int cp) { }

	// RVA: 0x2382700 Offset: 0x2382700 VA: 0x2382700
	private static string Compose(string source, int checkType) { }

	// RVA: 0x2382960 Offset: 0x2382960 VA: 0x2382960
	private static StringBuilder Combine(string source, int start, int checkType) { }

	// RVA: 0x2382AA0 Offset: 0x2382AA0 VA: 0x2382AA0
	private static void Combine(StringBuilder sb, int i, int checkType) { }

	// RVA: 0x2382D30 Offset: 0x2382D30 VA: 0x2382D30
	private static int CombineHangul(StringBuilder sb, string s, int current) { }

	// RVA: 0x2383218 Offset: 0x2383218 VA: 0x2383218
	private static int Fetch(StringBuilder sb, string s, int i) { }

	// RVA: 0x2382FC8 Offset: 0x2382FC8 VA: 0x2382FC8
	private static int TryComposeWithPreviousStarter(StringBuilder sb, string s, int current) { }

	// RVA: 0x23834D8 Offset: 0x23834D8 VA: 0x23834D8
	private static int TryCompose(int i, int starter, int candidate) { }

	// RVA: 0x2383628 Offset: 0x2383628 VA: 0x2383628
	private static string Decompose(string source, int checkType) { }

	// RVA: 0x2382808 Offset: 0x2382808 VA: 0x2382808
	private static void Decompose(string source, ref StringBuilder sb, int checkType) { }

	// RVA: 0x2383A28 Offset: 0x2383A28 VA: 0x2383A28
	private static void ReorderCanonical(string src, ref StringBuilder sb, int start) { }

	// RVA: 0x23836C4 Offset: 0x23836C4 VA: 0x23836C4
	private static void DecomposeChar(ref StringBuilder sb, ref int[] buf, string s, int i, int checkType, ref int start) { }

	// RVA: 0x2382BCC Offset: 0x2382BCC VA: 0x2382BCC
	public static NormalizationCheck QuickCheck(char c, int type) { }

	// RVA: 0x2383F08 Offset: 0x2383F08 VA: 0x2383F08
	private static int GetCanonicalHangul(int s, int[] buf, int bufIdx) { }

	// RVA: 0x2383CA8 Offset: 0x2383CA8 VA: 0x2383CA8
	private static int GetCanonical(int c, int[] buf, int bufIdx, int checkType) { }

	// RVA: 0x238400C Offset: 0x238400C VA: 0x238400C
	public static string Normalize(string source, NormalizationForm normalizationForm) { }

	// RVA: 0x23840F8 Offset: 0x23840F8 VA: 0x23840F8
	public static string Normalize(string source, int type) { }

	// RVA: 0x23841B0 Offset: 0x23841B0 VA: 0x23841B0
	private static void load_normalization_resource(out IntPtr props, out IntPtr mappedChars, out IntPtr charMapIndex, out IntPtr helperIndex, out IntPtr mapIdxToComposite, out IntPtr combiningClass) { }

	// RVA: 0x23841B4 Offset: 0x23841B4 VA: 0x23841B4
	private static void .cctor() { }
}

// Namespace: System.Text
