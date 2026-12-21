// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334357-334543

public class CacheControlHeaderValue : ICloneable // TypeDefIndex: 5547
{
	// Fields
	private List<NameValueHeaderValue> extensions; // 0x10
	private List<string> no_cache_headers; // 0x18
	private List<string> private_headers; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDFAA40 Offset: 0xDFAA40 VA: 0xDFAA40
	private Nullable<TimeSpan> <MaxAge>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDFAA50 Offset: 0xDFAA50 VA: 0xDFAA50
	private bool <MaxStale>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDFAA60 Offset: 0xDFAA60 VA: 0xDFAA60
	private Nullable<TimeSpan> <MaxStaleLimit>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDFAA70 Offset: 0xDFAA70 VA: 0xDFAA70
	private Nullable<TimeSpan> <MinFresh>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xDFAA80 Offset: 0xDFAA80 VA: 0xDFAA80
	private bool <MustRevalidate>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xDFAA90 Offset: 0xDFAA90 VA: 0xDFAA90
	private bool <NoCache>k__BackingField; // 0x61
	[CompilerGeneratedAttribute] // RVA: 0xDFAAA0 Offset: 0xDFAAA0 VA: 0xDFAAA0
	private bool <NoStore>k__BackingField; // 0x62
	[CompilerGeneratedAttribute] // RVA: 0xDFAAB0 Offset: 0xDFAAB0 VA: 0xDFAAB0
	private bool <NoTransform>k__BackingField; // 0x63
	[CompilerGeneratedAttribute] // RVA: 0xDFAAC0 Offset: 0xDFAAC0 VA: 0xDFAAC0
	private bool <OnlyIfCached>k__BackingField; // 0x64
	[CompilerGeneratedAttribute] // RVA: 0xDFAAD0 Offset: 0xDFAAD0 VA: 0xDFAAD0
	private bool <Private>k__BackingField; // 0x65
	[CompilerGeneratedAttribute] // RVA: 0xDFAAE0 Offset: 0xDFAAE0 VA: 0xDFAAE0
	private bool <ProxyRevalidate>k__BackingField; // 0x66
	[CompilerGeneratedAttribute] // RVA: 0xDFAAF0 Offset: 0xDFAAF0 VA: 0xDFAAF0
	private bool <Public>k__BackingField; // 0x67
	[CompilerGeneratedAttribute] // RVA: 0xDFAB00 Offset: 0xDFAB00 VA: 0xDFAB00
	private Nullable<TimeSpan> <SharedMaxAge>k__BackingField; // 0x68

	// Properties
	public ICollection<NameValueHeaderValue> Extensions { get; }
	public Nullable<TimeSpan> MaxAge { get; set; }
	public bool MaxStale { get; set; }
	public Nullable<TimeSpan> MaxStaleLimit { get; set; }
	public Nullable<TimeSpan> MinFresh { get; set; }
	public bool MustRevalidate { get; set; }
	public bool NoCache { get; set; }
	public ICollection<string> NoCacheHeaders { get; }
	public bool NoStore { get; set; }
	public bool NoTransform { get; set; }
	public bool OnlyIfCached { get; set; }
	public bool Private { get; set; }
	public ICollection<string> PrivateHeaders { get; }
	public bool ProxyRevalidate { get; set; }
	public bool Public { get; set; }
	public Nullable<TimeSpan> SharedMaxAge { get; set; }

	// Methods

	// RVA: 0x1C0C130 Offset: 0x1C0C130 VA: 0x1C0C130
	public ICollection<NameValueHeaderValue> get_Extensions() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF78 Offset: 0xDFAF78 VA: 0xDFAF78
	// RVA: 0x1C0C1A4 Offset: 0x1C0C1A4 VA: 0x1C0C1A4
	public Nullable<TimeSpan> get_MaxAge() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF88 Offset: 0xDFAF88 VA: 0xDFAF88
	// RVA: 0x1C0C1B0 Offset: 0x1C0C1B0 VA: 0x1C0C1B0
	public void set_MaxAge(Nullable<TimeSpan> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAF98 Offset: 0xDFAF98 VA: 0xDFAF98
	// RVA: 0x1C0C1B8 Offset: 0x1C0C1B8 VA: 0x1C0C1B8
	public bool get_MaxStale() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFA8 Offset: 0xDFAFA8 VA: 0xDFAFA8
	// RVA: 0x1C0C1C0 Offset: 0x1C0C1C0 VA: 0x1C0C1C0
	public void set_MaxStale(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFB8 Offset: 0xDFAFB8 VA: 0xDFAFB8
	// RVA: 0x1C0C1CC Offset: 0x1C0C1CC VA: 0x1C0C1CC
	public Nullable<TimeSpan> get_MaxStaleLimit() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFC8 Offset: 0xDFAFC8 VA: 0xDFAFC8
	// RVA: 0x1C0C1D8 Offset: 0x1C0C1D8 VA: 0x1C0C1D8
	public void set_MaxStaleLimit(Nullable<TimeSpan> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFD8 Offset: 0xDFAFD8 VA: 0xDFAFD8
	// RVA: 0x1C0C1E0 Offset: 0x1C0C1E0 VA: 0x1C0C1E0
	public Nullable<TimeSpan> get_MinFresh() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFE8 Offset: 0xDFAFE8 VA: 0xDFAFE8
	// RVA: 0x1C0C1EC Offset: 0x1C0C1EC VA: 0x1C0C1EC
	public void set_MinFresh(Nullable<TimeSpan> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFAFF8 Offset: 0xDFAFF8 VA: 0xDFAFF8
	// RVA: 0x1C0C1F4 Offset: 0x1C0C1F4 VA: 0x1C0C1F4
	public bool get_MustRevalidate() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB008 Offset: 0xDFB008 VA: 0xDFB008
	// RVA: 0x1C0C1FC Offset: 0x1C0C1FC VA: 0x1C0C1FC
	public void set_MustRevalidate(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB018 Offset: 0xDFB018 VA: 0xDFB018
	// RVA: 0x1C0C208 Offset: 0x1C0C208 VA: 0x1C0C208
	public bool get_NoCache() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB028 Offset: 0xDFB028 VA: 0xDFB028
	// RVA: 0x1C0C210 Offset: 0x1C0C210 VA: 0x1C0C210
	public void set_NoCache(bool value) { }

	// RVA: 0x1C0C21C Offset: 0x1C0C21C VA: 0x1C0C21C
	public ICollection<string> get_NoCacheHeaders() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB038 Offset: 0xDFB038 VA: 0xDFB038
	// RVA: 0x1C0C290 Offset: 0x1C0C290 VA: 0x1C0C290
	public bool get_NoStore() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB048 Offset: 0xDFB048 VA: 0xDFB048
	// RVA: 0x1C0C298 Offset: 0x1C0C298 VA: 0x1C0C298
	public void set_NoStore(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB058 Offset: 0xDFB058 VA: 0xDFB058
	// RVA: 0x1C0C2A4 Offset: 0x1C0C2A4 VA: 0x1C0C2A4
	public bool get_NoTransform() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB068 Offset: 0xDFB068 VA: 0xDFB068
	// RVA: 0x1C0C2AC Offset: 0x1C0C2AC VA: 0x1C0C2AC
	public void set_NoTransform(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB078 Offset: 0xDFB078 VA: 0xDFB078
	// RVA: 0x1C0C2B8 Offset: 0x1C0C2B8 VA: 0x1C0C2B8
	public bool get_OnlyIfCached() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB088 Offset: 0xDFB088 VA: 0xDFB088
	// RVA: 0x1C0C2C0 Offset: 0x1C0C2C0 VA: 0x1C0C2C0
	public void set_OnlyIfCached(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB098 Offset: 0xDFB098 VA: 0xDFB098
	// RVA: 0x1C0C2CC Offset: 0x1C0C2CC VA: 0x1C0C2CC
	public bool get_Private() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0A8 Offset: 0xDFB0A8 VA: 0xDFB0A8
	// RVA: 0x1C0C2D4 Offset: 0x1C0C2D4 VA: 0x1C0C2D4
	public void set_Private(bool value) { }

	// RVA: 0x1C0C2E0 Offset: 0x1C0C2E0 VA: 0x1C0C2E0
	public ICollection<string> get_PrivateHeaders() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0B8 Offset: 0xDFB0B8 VA: 0xDFB0B8
	// RVA: 0x1C0C354 Offset: 0x1C0C354 VA: 0x1C0C354
	public bool get_ProxyRevalidate() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0C8 Offset: 0xDFB0C8 VA: 0xDFB0C8
	// RVA: 0x1C0C35C Offset: 0x1C0C35C VA: 0x1C0C35C
	public void set_ProxyRevalidate(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0D8 Offset: 0xDFB0D8 VA: 0xDFB0D8
	// RVA: 0x1C0C368 Offset: 0x1C0C368 VA: 0x1C0C368
	public bool get_Public() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0E8 Offset: 0xDFB0E8 VA: 0xDFB0E8
	// RVA: 0x1C0C370 Offset: 0x1C0C370 VA: 0x1C0C370
	public void set_Public(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB0F8 Offset: 0xDFB0F8 VA: 0xDFB0F8
	// RVA: 0x1C0C37C Offset: 0x1C0C37C VA: 0x1C0C37C
	public Nullable<TimeSpan> get_SharedMaxAge() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB108 Offset: 0xDFB108 VA: 0xDFB108
	// RVA: 0x1C0C388 Offset: 0x1C0C388 VA: 0x1C0C388
	public void set_SharedMaxAge(Nullable<TimeSpan> value) { }

	// RVA: 0x1C0C390 Offset: 0x1C0C390 VA: 0x1C0C390 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C0C714 Offset: 0x1C0C714 VA: 0x1C0C714 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C0CA9C Offset: 0x1C0CA9C VA: 0x1C0CA9C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C0CC94 Offset: 0x1C0CC94 VA: 0x1C0CC94
	public static bool TryParse(string input, out CacheControlHeaderValue parsedValue) { }

	// RVA: 0x1C0D6F8 Offset: 0x1C0D6F8 VA: 0x1C0D6F8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C0D580 Offset: 0x1C0D580 VA: 0x1C0D580
	public void .ctor() { }
}

// Namespace: System.Net.Http.Headers
[ExtensionAttribute] // RVA: 0xDFA970 Offset: 0xDFA970 VA: 0xDFA970
