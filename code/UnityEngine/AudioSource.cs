// namespace: UnityEngine
// kind: class
// source: dump.cs lines 286876-286937

public sealed class AudioSource : AudioBehaviour // TypeDefIndex: 4473
{
	// Properties
	public float volume { get; set; }
	[NativePropertyAttribute] // RVA: 0xDC8FC8 Offset: 0xDC8FC8 VA: 0xDC8FC8
	public AudioClip clip { set; }
	public bool isPlaying { get; }
	public bool loop { set; }

	// Methods

	// RVA: 0x2BB1ED4 Offset: 0x2BB1ED4 VA: 0x2BB1ED4
	private static void PlayHelper(AudioSource source, ulong delay) { }

	// RVA: 0x2BB1F24 Offset: 0x2BB1F24 VA: 0x2BB1F24
	private static void PlayOneShotHelper(AudioSource source, AudioClip clip, float volumeScale) { }

	// RVA: 0x2BB1F84 Offset: 0x2BB1F84 VA: 0x2BB1F84
	private void Stop(bool stopOneShots) { }

	// RVA: 0x2BB1FD4 Offset: 0x2BB1FD4 VA: 0x2BB1FD4
	public float get_volume() { }

	// RVA: 0x2BB2014 Offset: 0x2BB2014 VA: 0x2BB2014
	public void set_volume(float value) { }

	// RVA: 0x2BB2064 Offset: 0x2BB2064 VA: 0x2BB2064
	public void set_clip(AudioClip value) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDC8D50 Offset: 0xDC8D50 VA: 0xDC8D50
	// RVA: 0x2BB20B4 Offset: 0x2BB20B4 VA: 0x2BB20B4
	public void Play() { }

	// RVA: 0x2BB20F8 Offset: 0x2BB20F8 VA: 0x2BB20F8
	public void PlayOneShot(AudioClip clip, float volumeScale) { }

	// RVA: 0x2BB21F4 Offset: 0x2BB21F4 VA: 0x2BB21F4
	public void Stop() { }

	// RVA: 0x2BB2238 Offset: 0x2BB2238 VA: 0x2BB2238
	public void Pause() { }

	// RVA: 0x2BB2278 Offset: 0x2BB2278 VA: 0x2BB2278
	public void UnPause() { }

	[NativeNameAttribute] // RVA: 0xDC8D60 Offset: 0xDC8D60 VA: 0xDC8D60
	// RVA: 0x2BB22B8 Offset: 0x2BB22B8 VA: 0x2BB22B8
	public bool get_isPlaying() { }

	// RVA: 0x2BB22F8 Offset: 0x2BB22F8 VA: 0x2BB22F8
	public void set_loop(bool value) { }

	// RVA: 0x2BB2348 Offset: 0x2BB2348 VA: 0x2BB2348
	public void .ctor() { }
}

// Namespace: UnityEngine.Audio
[RequiredByNativeCodeAttribute] // RVA: 0xDC87EC Offset: 0xDC87EC VA: 0xDC87EC
[StaticAccessorAttribute] // RVA: 0xDC87EC Offset: 0xDC87EC VA: 0xDC87EC
[NativeHeaderAttribute] // RVA: 0xDC87EC Offset: 0xDC87EC VA: 0xDC87EC
[NativeHeaderAttribute] // RVA: 0xDC87EC Offset: 0xDC87EC VA: 0xDC87EC
[NativeHeaderAttribute] // RVA: 0xDC87EC Offset: 0xDC87EC VA: 0xDC87EC
