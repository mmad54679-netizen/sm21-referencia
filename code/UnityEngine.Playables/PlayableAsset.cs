// namespace: UnityEngine.Playables
// kind: class
// source: dump.cs lines 281599-281630

public abstract class PlayableAsset : ScriptableObject, IPlayableAsset // TypeDefIndex: 4323
{
	// Properties
	public virtual double duration { get; }
	public virtual IEnumerable<PlayableBinding> outputs { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 6
	public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner);

	// RVA: 0x24DCB64 Offset: 0x24DCB64 VA: 0x24DCB64 Slot: 7
	public virtual double get_duration() { }

	// RVA: 0x24DCBCC Offset: 0x24DCBCC VA: 0x24DCBCC Slot: 8
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB6F0 Offset: 0xDBB6F0 VA: 0xDBB6F0
	// RVA: 0x24DCC34 Offset: 0x24DCC34 VA: 0x24DCC34
	internal static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB700 Offset: 0xDBB700 VA: 0xDBB700
	// RVA: 0x24DCD14 Offset: 0x24DCD14 VA: 0x24DCD14
	internal static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble) { }

	// RVA: 0x24DCD48 Offset: 0x24DCD48 VA: 0x24DCD48
	protected void .ctor() { }
}

// Namespace: UnityEngine.Playables
[RequiredByNativeCodeAttribute] // RVA: 0xDB18B4 Offset: 0xDB18B4 VA: 0xDB18B4
[Serializable]
