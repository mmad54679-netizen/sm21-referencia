// namespace: GooglePlayGames.Native
// kind: interface
// source: dump.cs lines 561014-561031

internal interface IClientImpl // TypeDefIndex: 11188
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract PlatformConfiguration CreatePlatformConfiguration(PlayGamesClientConfiguration clientConfig);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract TokenClient CreateTokenClient(bool reset);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void GetPlayerStats(IntPtr apiClientPtr, Action<CommonStatusCodes, PlayerStats> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void SetGravityForPopups(IntPtr apiClient, Gravity gravity);
}

// Namespace: GooglePlayGames.Native
