// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 211529-211695

public class Regex : ISerializable // TypeDefIndex: 2588
{
	// Fields
	protected internal string pattern; // 0x10
	protected internal RegexRunnerFactory factory; // 0x18
	protected internal RegexOptions roptions; // 0x20
	private static readonly TimeSpan MaximumMatchTimeout; // 0x0
	public static readonly TimeSpan InfiniteMatchTimeout; // 0x8
	[OptionalFieldAttribute] // RVA: 0xDA427C Offset: 0xDA427C VA: 0xDA427C
	protected internal TimeSpan internalMatchTimeout; // 0x28
	private const string DefaultMatchTimeout_ConfigKeyName = "REGEX_DEFAULT_MATCH_TIMEOUT";
	internal static readonly TimeSpan FallbackDefaultMatchTimeout; // 0x10
	internal static readonly TimeSpan DefaultMatchTimeout; // 0x18
	protected internal Hashtable caps; // 0x30
	protected internal Hashtable capnames; // 0x38
	protected internal string[] capslist; // 0x40
	protected internal int capsize; // 0x48
	internal ExclusiveReference runnerref; // 0x50
	internal SharedReference replref; // 0x58
	internal RegexCode code; // 0x60
	internal bool refsInitialized; // 0x68
	internal static LinkedList<CachedCodeEntry> livecode; // 0x20
	internal static int cacheSize; // 0x28
	internal const int MaxOptionShift = 10;

	// Properties
	public RegexOptions Options { get; }
	public TimeSpan MatchTimeout { get; }
	public bool RightToLeft { get; }

	// Methods

	// RVA: 0x1FC2024 Offset: 0x1FC2024 VA: 0x1FC2024
	protected void .ctor() { }

	// RVA: 0x1FC20A0 Offset: 0x1FC20A0 VA: 0x1FC20A0
	public void .ctor(string pattern) { }

	// RVA: 0x1FC24E4 Offset: 0x1FC24E4 VA: 0x1FC24E4
	public void .ctor(string pattern, RegexOptions options) { }

	// RVA: 0x1FC2128 Offset: 0x1FC2128 VA: 0x1FC2128
	private void .ctor(string pattern, RegexOptions options, TimeSpan matchTimeout, bool useCache) { }

	// RVA: 0x1FC2F28 Offset: 0x1FC2F28 VA: 0x1FC2F28
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FC3084 Offset: 0x1FC3084 VA: 0x1FC3084 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo si, StreamingContext context) { }

	// RVA: 0x1FC2570 Offset: 0x1FC2570 VA: 0x1FC2570
	protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout) { }

	// RVA: 0x1FC3158 Offset: 0x1FC3158 VA: 0x1FC3158
	private static TimeSpan InitDefaultMatchTimeout() { }

	// RVA: 0x1FC33B0 Offset: 0x1FC33B0 VA: 0x1FC33B0
	public static string Unescape(string str) { }

	// RVA: 0x1FC3650 Offset: 0x1FC3650 VA: 0x1FC3650
	public RegexOptions get_Options() { }

	// RVA: 0x1FC3658 Offset: 0x1FC3658 VA: 0x1FC3658
	public TimeSpan get_MatchTimeout() { }

	// RVA: 0x1FC3660 Offset: 0x1FC3660 VA: 0x1FC3660
	public bool get_RightToLeft() { }

	// RVA: 0x1FC3678 Offset: 0x1FC3678 VA: 0x1FC3678 Slot: 3
	public override string ToString() { }

	// RVA: 0x1FC00C4 Offset: 0x1FC00C4 VA: 0x1FC00C4
	public string GroupNameFromNumber(int i) { }

	// RVA: 0x1FBFD8C Offset: 0x1FBFD8C VA: 0x1FBFD8C
	public int GroupNumberFromName(string name) { }

	// RVA: 0x1FC3680 Offset: 0x1FC3680 VA: 0x1FC3680
	public static bool IsMatch(string input, string pattern) { }

	// RVA: 0x1FC3798 Offset: 0x1FC3798 VA: 0x1FC3798
	public static bool IsMatch(string input, string pattern, RegexOptions options) { }

	// RVA: 0x1FC3704 Offset: 0x1FC3704 VA: 0x1FC3704
	public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x1FC3820 Offset: 0x1FC3820 VA: 0x1FC3820
	public bool IsMatch(string input) { }

	// RVA: 0x1FC38C8 Offset: 0x1FC38C8 VA: 0x1FC38C8
	public bool IsMatch(string input, int startat) { }

	// RVA: 0x1FC3980 Offset: 0x1FC3980 VA: 0x1FC3980
	public static Match Match(string input, string pattern) { }

	// RVA: 0x1FC3A04 Offset: 0x1FC3A04 VA: 0x1FC3A04
	public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x1FC3A98 Offset: 0x1FC3A98 VA: 0x1FC3A98
	public Match Match(string input) { }

	// RVA: 0x1FC3B40 Offset: 0x1FC3B40 VA: 0x1FC3B40
	public Match Match(string input, int startat) { }

	// RVA: 0x1FC3BEC Offset: 0x1FC3BEC VA: 0x1FC3BEC
	public static MatchCollection Matches(string input, string pattern) { }

	// RVA: 0x1FC3C70 Offset: 0x1FC3C70 VA: 0x1FC3C70
	public static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x1FC3D04 Offset: 0x1FC3D04 VA: 0x1FC3D04
	public MatchCollection Matches(string input) { }

	// RVA: 0x1FC3DAC Offset: 0x1FC3DAC VA: 0x1FC3DAC
	public MatchCollection Matches(string input, int startat) { }

	// RVA: 0x1FC3E78 Offset: 0x1FC3E78 VA: 0x1FC3E78
	public static string Replace(string input, string pattern, string replacement) { }

	// RVA: 0x1FC3FA0 Offset: 0x1FC3FA0 VA: 0x1FC3FA0
	public static string Replace(string input, string pattern, string replacement, RegexOptions options) { }

	// RVA: 0x1FC3F04 Offset: 0x1FC3F04 VA: 0x1FC3F04
	public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x1FC4038 Offset: 0x1FC4038 VA: 0x1FC4038
	public string Replace(string input, string replacement) { }

	// RVA: 0x1FC40EC Offset: 0x1FC40EC VA: 0x1FC40EC
	public string Replace(string input, string replacement, int count, int startat) { }

	// RVA: 0x1FC43F4 Offset: 0x1FC43F4 VA: 0x1FC43F4
	public static string Replace(string input, string pattern, MatchEvaluator evaluator) { }

	// RVA: 0x1FC4480 Offset: 0x1FC4480 VA: 0x1FC4480
	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout) { }

	// RVA: 0x1FC451C Offset: 0x1FC451C VA: 0x1FC451C
	public string Replace(string input, MatchEvaluator evaluator) { }

	// RVA: 0x1FC45D0 Offset: 0x1FC45D0 VA: 0x1FC45D0
	public string Replace(string input, MatchEvaluator evaluator, int count, int startat) { }

	// RVA: 0x1FC2AB0 Offset: 0x1FC2AB0 VA: 0x1FC2AB0
	protected void InitializeReferences() { }

	// RVA: 0x1FC07CC Offset: 0x1FC07CC VA: 0x1FC07CC
	internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat) { }

	// RVA: 0x1FC26E0 Offset: 0x1FC26E0 VA: 0x1FC26E0
	private static CachedCodeEntry LookupCachedAndUpdate(string key) { }

	// RVA: 0x1FC2B90 Offset: 0x1FC2B90 VA: 0x1FC2B90
	private CachedCodeEntry CacheCode(string key) { }

	// RVA: 0x1FC366C Offset: 0x1FC366C VA: 0x1FC366C
	protected bool UseOptionR() { }

	// RVA: 0x1FC4688 Offset: 0x1FC4688 VA: 0x1FC4688
	internal bool UseOptionInvariant() { }

	// RVA: 0x1FC4700 Offset: 0x1FC4700 VA: 0x1FC4700
	private static void .cctor() { }
}

// Namespace: System.Text.RegularExpressions
[Serializable]
