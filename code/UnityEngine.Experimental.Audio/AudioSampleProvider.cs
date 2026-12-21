// namespace: UnityEngine.Experimental.Audio
// kind: class
// source: dump.cs lines 287116-287137

public class AudioSampleProvider // TypeDefIndex: 4479
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDC8C38 Offset: 0xDC8C38 VA: 0xDC8C38
	[CompilerGeneratedAttribute] // RVA: 0xDC8C38 Offset: 0xDC8C38 VA: 0xDC8C38
	private AudioSampleProvider.SampleFramesHandler sampleFramesAvailable; // 0x10
	[DebuggerBrowsableAttribute] // RVA: 0xDC8C74 Offset: 0xDC8C74 VA: 0xDC8C74
	[CompilerGeneratedAttribute] // RVA: 0xDC8C74 Offset: 0xDC8C74 VA: 0xDC8C74
	private AudioSampleProvider.SampleFramesHandler sampleFramesOverflow; // 0x18

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDC8E38 Offset: 0xDC8E38 VA: 0xDC8E38
	// RVA: 0x2BB2350 Offset: 0x2BB2350 VA: 0x2BB2350
	private void InvokeSampleFramesAvailable(int sampleFrameCount) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC8E48 Offset: 0xDC8E48 VA: 0xDC8E48
	// RVA: 0x2BB2778 Offset: 0x2BB2778 VA: 0x2BB2778
	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount) { }
}

// Namespace: 
