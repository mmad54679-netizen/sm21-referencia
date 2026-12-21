// namespace: (global)
// kind: struct
// source: dump.cs lines 569905-569929

public struct SavedGameMetadataUpdate.Builder // TypeDefIndex: 11501
{
	// Fields
	internal bool mDescriptionUpdated; // 0x0
	internal string mNewDescription; // 0x8
	internal bool mCoverImageUpdated; // 0x10
	internal byte[] mNewPngCoverImage; // 0x18
	internal Nullable<TimeSpan> mNewPlayedTime; // 0x20

	// Methods

	// RVA: 0xF60170 Offset: 0xF60170 VA: 0xF60170
	public SavedGameMetadataUpdate.Builder WithUpdatedDescription(string description) { }

	// RVA: 0xF60178 Offset: 0xF60178 VA: 0xF60178
	public SavedGameMetadataUpdate.Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage) { }

	// RVA: 0xF60198 Offset: 0xF60198 VA: 0xF60198
	public SavedGameMetadataUpdate.Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime) { }

	// RVA: 0xF601A0 Offset: 0xF601A0 VA: 0xF601A0
	public SavedGameMetadataUpdate Build() { }
}

// Namespace: GooglePlayGames.BasicApi.Nearby
