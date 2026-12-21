// namespace: UnityEngine.SocialPlatforms
// kind: interface
// source: dump.cs lines 294979-294993

public interface ILocalUser : IUserProfile // TypeDefIndex: 4647
{
	// Properties
	public abstract bool authenticated { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void Authenticate(Action<bool, string> callback);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract bool get_authenticated();
}

// Namespace: UnityEngine.SocialPlatforms
