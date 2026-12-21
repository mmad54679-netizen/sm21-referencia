// namespace: Mono.Net.Security
// kind: class
// source: dump.cs lines 210013-210050

internal static class MonoTlsProviderFactory // TypeDefIndex: 2544
{
	// Fields
	private static object locker; // 0x0
	private static bool initialized; // 0x8
	private static MonoTlsProvider defaultProvider; // 0x10
	private static Dictionary<string, Tuple<Guid, string>> providerRegistration; // 0x18
	private static Dictionary<Guid, MonoTlsProvider> providerCache; // 0x20
	internal static readonly Guid UnityTlsId; // 0x28
	internal static readonly Guid AppleTlsId; // 0x38
	internal static readonly Guid BtlsId; // 0x48
	internal static readonly Guid LegacyId; // 0x58

	// Methods

	// RVA: 0x1CFB5A0 Offset: 0x1CFB5A0 VA: 0x1CFB5A0
	internal static MonoTlsProvider GetProviderInternal() { }

	// RVA: 0x1CFB69C Offset: 0x1CFB69C VA: 0x1CFB69C
	internal static void InitializeInternal() { }

	// RVA: 0x1CFBE5C Offset: 0x1CFBE5C VA: 0x1CFBE5C
	private static MonoTlsProvider LookupProvider(string name, bool throwOnError) { }

	// RVA: 0x1CFB9FC Offset: 0x1CFB9FC VA: 0x1CFB9FC
	private static void InitializeProviderRegistration() { }

	// RVA: 0x1CFBDC0 Offset: 0x1CFBDC0 VA: 0x1CFBDC0
	private static MonoTlsProvider CreateDefaultProviderImpl() { }

	// RVA: 0x1CF7484 Offset: 0x1CF7484 VA: 0x1CF7484
	internal static MonoTlsProvider GetProvider() { }

	// RVA: 0x1CFC368 Offset: 0x1CFC368 VA: 0x1CFC368
	private static void .cctor() { }
}

// Namespace: Mono.Net.Security
