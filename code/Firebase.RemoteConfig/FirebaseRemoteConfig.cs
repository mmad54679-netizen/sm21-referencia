// namespace: Firebase.RemoteConfig
// kind: class
// source: dump.cs lines 366016-366060

public sealed class FirebaseRemoteConfig // TypeDefIndex: 6458
{
	// Fields
	private static FirebaseApp app; // 0x0

	// Properties
	public static ConfigInfo Info { get; }

	// Methods

	// RVA: 0x2B8FF20 Offset: 0x2B8FF20 VA: 0x2B8FF20
	private static void .cctor() { }

	// RVA: 0x2B8FF98 Offset: 0x2B8FF98 VA: 0x2B8FF98
	internal static Task FetchAsync(ulong cache_expiration_in_seconds) { }

	// RVA: 0x2B900D4 Offset: 0x2B900D4 VA: 0x2B900D4
	public static bool ActivateFetched() { }

	// RVA: 0x2B901DC Offset: 0x2B901DC VA: 0x2B901DC
	internal static ConfigInfo GetInfo() { }

	// RVA: 0x2B90300 Offset: 0x2B90300 VA: 0x2B90300
	internal static void SetDefaultsInternal(StringStringMap default_dict) { }

	// RVA: 0x2B90424 Offset: 0x2B90424 VA: 0x2B90424
	internal static ConfigValueInternal GetConfigValueInternal(string key) { }

	// RVA: 0x2B90574 Offset: 0x2B90574 VA: 0x2B90574
	private static StringStringMap ConvertDictionaryToMap(IDictionary<string, object> oldMap) { }

	// RVA: 0x2B90C3C Offset: 0x2B90C3C VA: 0x2B90C3C
	public static void SetDefaults(IDictionary<string, object> defaults) { }

	// RVA: 0x2B90CA4 Offset: 0x2B90CA4 VA: 0x2B90CA4
	public static Task FetchAsync(TimeSpan cacheExpiration) { }

	// RVA: 0x2B90D38 Offset: 0x2B90D38 VA: 0x2B90D38
	public static ConfigValue GetValue(string key) { }

	// RVA: 0x2B90E1C Offset: 0x2B90E1C VA: 0x2B90E1C
	public static ConfigInfo get_Info() { }
}

// Namespace: Firebase.RemoteConfig
