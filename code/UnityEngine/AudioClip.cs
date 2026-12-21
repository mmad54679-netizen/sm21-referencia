// namespace: UnityEngine
// kind: class
// source: dump.cs lines 286725-286813

public sealed class AudioClip : Object // TypeDefIndex: 4468
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDC8BC0 Offset: 0xDC8BC0 VA: 0xDC8BC0
	[CompilerGeneratedAttribute] // RVA: 0xDC8BC0 Offset: 0xDC8BC0 VA: 0xDC8BC0
	private AudioClip.PCMReaderCallback m_PCMReaderCallback; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDC8BFC Offset: 0xDC8BFC VA: 0xDC8BFC
	[DebuggerBrowsableAttribute] // RVA: 0xDC8BFC Offset: 0xDC8BFC VA: 0xDC8BFC
	private AudioClip.PCMSetPositionCallback m_PCMSetPositionCallback; // 0x20

	// Properties
	[NativePropertyAttribute] // RVA: 0xDC8EE8 Offset: 0xDC8EE8 VA: 0xDC8EE8
	public float length { get; }
	[NativePropertyAttribute] // RVA: 0xDC8F20 Offset: 0xDC8F20 VA: 0xDC8F20
	public int samples { get; }
	[NativePropertyAttribute] // RVA: 0xDC8F58 Offset: 0xDC8F58 VA: 0xDC8F58
	public int channels { get; }
	public int frequency { get; }

	// Methods

	// RVA: 0x2BB0444 Offset: 0x2BB0444 VA: 0x2BB0444
	private void .ctor() { }

	// RVA: 0x2BB04B0 Offset: 0x2BB04B0 VA: 0x2BB04B0
	private static bool GetData(AudioClip clip, [Out] float[] data, int numSamples, int samplesOffset) { }

	// RVA: 0x2BB0518 Offset: 0x2BB0518 VA: 0x2BB0518
	private static bool SetData(AudioClip clip, float[] data, int numsamples, int samplesOffset) { }

	// RVA: 0x2BB0580 Offset: 0x2BB0580 VA: 0x2BB0580
	private static AudioClip Construct_Internal() { }

	// RVA: 0x2BB05B4 Offset: 0x2BB05B4 VA: 0x2BB05B4
	private string GetName() { }

	// RVA: 0x2BB05F4 Offset: 0x2BB05F4 VA: 0x2BB05F4
	private void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	// RVA: 0x2BAF47C Offset: 0x2BAF47C VA: 0x2BAF47C
	public float get_length() { }

	// RVA: 0x2BB0674 Offset: 0x2BB0674 VA: 0x2BB0674
	public int get_samples() { }

	// RVA: 0x2BB06B4 Offset: 0x2BB06B4 VA: 0x2BB06B4
	public int get_channels() { }

	// RVA: 0x2BB06F4 Offset: 0x2BB06F4 VA: 0x2BB06F4
	public int get_frequency() { }

	// RVA: 0x2BB0734 Offset: 0x2BB0734 VA: 0x2BB0734
	public bool GetData(float[] data, int offsetSamples) { }

	// RVA: 0x2BB08C0 Offset: 0x2BB08C0 VA: 0x2BB08C0
	public bool SetData(float[] data, int offsetSamples) { }

	// RVA: 0x2BB0AD8 Offset: 0x2BB0AD8 VA: 0x2BB0AD8
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream) { }

	// RVA: 0x2BB0AE8 Offset: 0x2BB0AE8 VA: 0x2BB0AE8
	public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, AudioClip.PCMReaderCallback pcmreadercallback, AudioClip.PCMSetPositionCallback pcmsetpositioncallback) { }

	[CompilerGeneratedAttribute] // RVA: 0xDC8CF0 Offset: 0xDC8CF0 VA: 0xDC8CF0
	// RVA: 0x2BB0CA4 Offset: 0x2BB0CA4 VA: 0x2BB0CA4
	private void add_m_PCMReaderCallback(AudioClip.PCMReaderCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDC8D00 Offset: 0xDC8D00 VA: 0xDC8D00
	// RVA: 0x2BB0DEC Offset: 0x2BB0DEC VA: 0x2BB0DEC
	private void remove_m_PCMReaderCallback(AudioClip.PCMReaderCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDC8D10 Offset: 0xDC8D10 VA: 0xDC8D10
	// RVA: 0x2BB0D48 Offset: 0x2BB0D48 VA: 0x2BB0D48
	private void add_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDC8D20 Offset: 0xDC8D20 VA: 0xDC8D20
	// RVA: 0x2BB0E90 Offset: 0x2BB0E90 VA: 0x2BB0E90
	private void remove_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC8D30 Offset: 0xDC8D30 VA: 0xDC8D30
	// RVA: 0x2BB0F34 Offset: 0x2BB0F34 VA: 0x2BB0F34
	private void InvokePCMReaderCallback_Internal(float[] data) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDC8D40 Offset: 0xDC8D40 VA: 0xDC8D40
	// RVA: 0x2BB12D8 Offset: 0x2BB12D8 VA: 0x2BB12D8
	private void InvokePCMSetPositionCallback_Internal(int position) { }
}

// Namespace: 
