// namespace: UnityEngine.SocialPlatforms
// kind: interface
// source: dump.cs lines 294958-294978

public interface ISocialPlatform // TypeDefIndex: 4646
{
	// Properties
	public abstract ILocalUser localUser { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract ILocalUser get_localUser();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void Authenticate(ILocalUser user, Action<bool> callback);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void Authenticate(ILocalUser user, Action<bool, string> callback);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract bool GetLoading(ILeaderboard board);
}

// Namespace: UnityEngine.SocialPlatforms
