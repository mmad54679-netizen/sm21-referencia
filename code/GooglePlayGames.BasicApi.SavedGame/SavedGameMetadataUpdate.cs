// namespace: GooglePlayGames.BasicApi.SavedGame
// kind: struct
// source: dump.cs lines 569863-569904

public struct SavedGameMetadataUpdate // TypeDefIndex: 11500
{
	// Fields
	private readonly bool mDescriptionUpdated; // 0x0
	private readonly string mNewDescription; // 0x8
	private readonly bool mCoverImageUpdated; // 0x10
	private readonly byte[] mNewPngCoverImage; // 0x18
	private readonly Nullable<TimeSpan> mNewPlayedTime; // 0x20

	// Properties
	public bool IsDescriptionUpdated { get; }
	public string UpdatedDescription { get; }
	public bool IsCoverImageUpdated { get; }
	public byte[] UpdatedPngCoverImage { get; }
	public bool IsPlayedTimeUpdated { get; }
	public Nullable<TimeSpan> UpdatedPlayedTime { get; }

	// Methods

	// RVA: 0xF60088 Offset: 0xF60088 VA: 0xF60088
	private void .ctor(SavedGameMetadataUpdate.Builder builder) { }

	// RVA: 0xF600C4 Offset: 0xF600C4 VA: 0xF600C4
	public bool get_IsDescriptionUpdated() { }

	// RVA: 0xF600CC Offset: 0xF600CC VA: 0xF600CC
	public string get_UpdatedDescription() { }

	// RVA: 0xF600D4 Offset: 0xF600D4 VA: 0xF600D4
	public bool get_IsCoverImageUpdated() { }

	// RVA: 0xF600DC Offset: 0xF600DC VA: 0xF600DC
	public byte[] get_UpdatedPngCoverImage() { }

	// RVA: 0xF600E4 Offset: 0xF600E4 VA: 0xF600E4
	public bool get_IsPlayedTimeUpdated() { }

	// RVA: 0xF60128 Offset: 0xF60128 VA: 0xF60128
	public Nullable<TimeSpan> get_UpdatedPlayedTime() { }
}

// Namespace: 
