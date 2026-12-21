// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280402-280441

public struct RenderQueueRange : IEquatable<RenderQueueRange> // TypeDefIndex: 4285
{
	// Fields
	private int m_LowerBound; // 0x0
	private int m_UpperBound; // 0x4
	private const int k_MinimumBound = 0;
	public static readonly int minimumBound; // 0x0
	private const int k_MaximumBound = 5000;
	public static readonly int maximumBound; // 0x4

	// Properties
	public static RenderQueueRange all { get; }
	public static RenderQueueRange opaque { get; }
	public static RenderQueueRange transparent { get; }

	// Methods

	// RVA: 0x22FA288 Offset: 0x22FA288 VA: 0x22FA288
	public static RenderQueueRange get_all() { }

	// RVA: 0x22FC734 Offset: 0x22FC734 VA: 0x22FC734
	public static RenderQueueRange get_opaque() { }

	// RVA: 0x22FC73C Offset: 0x22FC73C VA: 0x22FC73C
	public static RenderQueueRange get_transparent() { }

	// RVA: 0xF54628 Offset: 0xF54628 VA: 0xF54628 Slot: 4
	public bool Equals(RenderQueueRange other) { }

	// RVA: 0xF54650 Offset: 0xF54650 VA: 0xF54650 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF54658 Offset: 0xF54658 VA: 0xF54658 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FC7E0 Offset: 0x22FC7E0 VA: 0x22FC7E0
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
