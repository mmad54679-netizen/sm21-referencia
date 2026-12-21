// namespace: GooglePlayGames.Native
// kind: class
// source: dump.cs lines 558676-558700

public class NativeNearbyConnectionClientFactory // TypeDefIndex: 11093
{
	// Fields
	private static NearbyConnectionsManager sManager; // 0x0
	private static Action<INearbyConnectionClient> sCreationCallback; // 0x8

	// Methods

	// RVA: 0x2212554 Offset: 0x2212554 VA: 0x2212554
	internal static NearbyConnectionsManager GetManager() { }

	// RVA: 0x22125AC Offset: 0x22125AC VA: 0x22125AC
	public static void Create(Action<INearbyConnectionClient> callback) { }

	// RVA: 0x2212670 Offset: 0x2212670 VA: 0x2212670
	internal static void InitializeFactory() { }

	// RVA: 0x22128C4 Offset: 0x22128C4 VA: 0x22128C4
	internal static void OnManagerInitialized(NearbyConnectionsStatus.InitializationStatus status) { }

	// RVA: 0x2212B34 Offset: 0x2212B34 VA: 0x2212B34
	public void .ctor() { }
}

// Namespace: GooglePlayGames.Native
