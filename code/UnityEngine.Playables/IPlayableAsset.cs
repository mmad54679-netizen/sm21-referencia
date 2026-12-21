// namespace: UnityEngine.Playables
// kind: interface
// source: dump.cs lines 281581-281598

public interface IPlayableAsset // TypeDefIndex: 4322
{
	// Properties
	public abstract double duration { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract double get_duration();
}

// Namespace: UnityEngine.Playables
[RequiredByNativeCodeAttribute] // RVA: 0xDB1828 Offset: 0xDB1828 VA: 0xDB1828
[AssetFileNameExtensionAttribute] // RVA: 0xDB1828 Offset: 0xDB1828 VA: 0xDB1828
[Serializable]
