// namespace: UnityEngine.Playables
// kind: struct
// source: dump.cs lines 282841-282869

public struct ScriptPlayableOutput : IPlayableOutput // TypeDefIndex: 4337
{
	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static ScriptPlayableOutput Null { get; }

	// Methods

	// RVA: 0x24DFE6C Offset: 0x24DFE6C VA: 0x24DFE6C
	public static ScriptPlayableOutput Create(PlayableGraph graph, string name) { }

	// RVA: 0xF5B9C0 Offset: 0xF5B9C0 VA: 0xF5B9C0
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x24DFEEC Offset: 0x24DFEEC VA: 0x24DFEEC
	public static ScriptPlayableOutput get_Null() { }

	// RVA: 0xF5B9C8 Offset: 0xF5B9C8 VA: 0xF5B9C8 Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x24DFEE8 Offset: 0x24DFEE8 VA: 0x24DFEE8
	public static PlayableOutput op_Implicit(ScriptPlayableOutput output) { }
}

// Namespace: UnityEngine.Experimental.U2D
[NativeHeaderAttribute] // RVA: 0xDB1AF4 Offset: 0xDB1AF4 VA: 0xDB1AF4
[RequiredByNativeCodeAttribute] // RVA: 0xDB1AF4 Offset: 0xDB1AF4 VA: 0xDB1AF4
