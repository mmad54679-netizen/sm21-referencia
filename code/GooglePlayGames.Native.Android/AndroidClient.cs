// namespace: GooglePlayGames.Native.Android
// kind: class
// source: dump.cs lines 561065-561098

internal class AndroidClient : IClientImpl // TypeDefIndex: 11190
{
	// Fields
	internal const string BridgeActivityClass = "com.google.games.bridge.NativeBridgeActivity";
	private const string LaunchBridgeMethod = "launchBridgeIntent";
	private const string LaunchBridgeSignature = "(Landroid/app/Activity;Landroid/content/Intent;)V";
	private TokenClient tokenClient; // 0x10
	private static AndroidJavaObject invisible; // 0x0

	// Methods

	// RVA: 0x2877CA8 Offset: 0x2877CA8 VA: 0x2877CA8 Slot: 4
	public PlatformConfiguration CreatePlatformConfiguration(PlayGamesClientConfiguration clientConfig) { }

	// RVA: 0x2877ECC Offset: 0x2877ECC VA: 0x2877ECC Slot: 5
	public TokenClient CreateTokenClient(bool reset) { }

	// RVA: 0x2877FBC Offset: 0x2877FBC VA: 0x2877FBC
	private static void LaunchBridgeIntent(IntPtr bridgedIntent) { }

	// RVA: 0x2878534 Offset: 0x2878534 VA: 0x2878534
	public void Signout() { }

	// RVA: 0x28785F0 Offset: 0x28785F0 VA: 0x28785F0 Slot: 6
	public void GetPlayerStats(IntPtr apiClient, Action<CommonStatusCodes, PlayerStats> callback) { }

	// RVA: 0x2878838 Offset: 0x2878838 VA: 0x2878838 Slot: 7
	public void SetGravityForPopups(IntPtr apiClient, Gravity gravity) { }

	// RVA: 0x28788B0 Offset: 0x28788B0 VA: 0x28788B0
	public void .ctor() { }
}

// Namespace: 
