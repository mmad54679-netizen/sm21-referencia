// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 281667-281697

public struct PlayableBinding // TypeDefIndex: 4325
{
	// Fields
	private string m_StreamName; // 0x0
	private Object m_SourceObject; // 0x8
	private Type m_SourceBindingType; // 0x10
	private PlayableBinding.CreateOutputMethod m_CreateOutputMethod; // 0x18
	public static readonly PlayableBinding[] None; // 0x0
	public static readonly double DefaultDuration; // 0x8

	// Properties
	public Object sourceObject { get; }

	// Methods

	// RVA: 0xF5B4FC Offset: 0xF5B4FC VA: 0xF5B4FC
	public Object get_sourceObject() { }

	// RVA: 0xF5B504 Offset: 0xF5B504 VA: 0xF5B504
	internal PlayableOutput CreateOutput(PlayableGraph graph) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDBB710 Offset: 0xDBB710 VA: 0xDBB710
	// RVA: 0x24DD12C Offset: 0x24DD12C VA: 0x24DD12C
	internal static PlayableBinding CreateInternal(string name, Object sourceObject, Type sourceType, PlayableBinding.CreateOutputMethod createFunction) { }

	// RVA: 0x24DD138 Offset: 0x24DD138 VA: 0x24DD138
	private static void .cctor() { }
}

// Namespace: 
[VisibleToOtherModulesAttribute] // RVA: 0xDB18C4 Offset: 0xDB18C4 VA: 0xDB18C4
