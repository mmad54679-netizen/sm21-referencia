// namespace: GooglePlayGames.BasicApi.SavedGame
// kind: class
// source: dump.cs lines 569774-569791

public sealed class ConflictCallback : MulticastDelegate // TypeDefIndex: 11496
{
	// Methods

	// RVA: 0x2876988 Offset: 0x2876988 VA: 0x2876988
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2876998 Offset: 0x2876998 VA: 0x2876998 Slot: 12
	public virtual void Invoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData) { }

	// RVA: 0x2876E04 Offset: 0x2876E04 VA: 0x2876E04 Slot: 13
	public virtual IAsyncResult BeginInvoke(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData, AsyncCallback callback, object object) { }

	// RVA: 0x2876E38 Offset: 0x2876E38 VA: 0x2876E38 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: GooglePlayGames.BasicApi.SavedGame
