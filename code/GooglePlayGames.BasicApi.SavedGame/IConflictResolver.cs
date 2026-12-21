// namespace: GooglePlayGames.BasicApi.SavedGame
// kind: interface
// source: dump.cs lines 569819-569830

public interface IConflictResolver // TypeDefIndex: 11498
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void ChooseMetadata(ISavedGameMetadata chosenMetadata);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData);
}

// Namespace: GooglePlayGames.BasicApi.SavedGame
