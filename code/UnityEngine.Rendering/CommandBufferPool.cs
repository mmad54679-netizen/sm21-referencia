// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 310108-310130

public static class CommandBufferPool // TypeDefIndex: 5041
{
	// Fields
	private static ObjectPool<CommandBuffer> s_BufferPool; // 0x0

	// Methods

	// RVA: 0x1BE7F6C Offset: 0x1BE7F6C VA: 0x1BE7F6C
	public static CommandBuffer Get() { }

	// RVA: 0x1BE800C Offset: 0x1BE800C VA: 0x1BE800C
	public static CommandBuffer Get(string name) { }

	// RVA: 0x1BE80A8 Offset: 0x1BE80A8 VA: 0x1BE80A8
	public static void Release(CommandBuffer buffer) { }

	// RVA: 0x1BE812C Offset: 0x1BE812C VA: 0x1BE812C
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF506C Offset: 0xDF506C VA: 0xDF506C
[Serializable]
