// namespace: UnityEngine.Playables
// kind: class
// source: dump.cs lines 294754-294852

public class PlayableDirector : Behaviour, IExposedPropertyTable // TypeDefIndex: 4640
{
	// Fields
	[DebuggerBrowsableAttribute] // RVA: 0xDDE6B4 Offset: 0xDDE6B4 VA: 0xDDE6B4
	[CompilerGeneratedAttribute] // RVA: 0xDDE6B4 Offset: 0xDDE6B4 VA: 0xDDE6B4
	private Action<PlayableDirector> played; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDDE6F0 Offset: 0xDDE6F0 VA: 0xDDE6F0
	[DebuggerBrowsableAttribute] // RVA: 0xDDE6F0 Offset: 0xDDE6F0 VA: 0xDDE6F0
	private Action<PlayableDirector> paused; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDDE72C Offset: 0xDDE72C VA: 0xDDE72C
	[DebuggerBrowsableAttribute] // RVA: 0xDDE72C Offset: 0xDDE72C VA: 0xDDE72C
	private Action<PlayableDirector> stopped; // 0x28

	// Properties
	public DirectorWrapMode extrapolationMode { get; }
	public PlayableAsset playableAsset { get; }
	public PlayableGraph playableGraph { get; }
	public double time { get; set; }
	public double duration { get; }

	// Methods

	// RVA: 0x2BD0034 Offset: 0x2BD0034 VA: 0x2BD0034
	public DirectorWrapMode get_extrapolationMode() { }

	// RVA: 0x2BD00B4 Offset: 0x2BD00B4 VA: 0x2BD00B4
	public PlayableAsset get_playableAsset() { }

	// RVA: 0x2BD019C Offset: 0x2BD019C VA: 0x2BD019C
	public PlayableGraph get_playableGraph() { }

	// RVA: 0x2BD01F8 Offset: 0x2BD01F8 VA: 0x2BD01F8
	public void set_time(double value) { }

	// RVA: 0x2BD0248 Offset: 0x2BD0248 VA: 0x2BD0248
	public double get_time() { }

	// RVA: 0x2BD0288 Offset: 0x2BD0288 VA: 0x2BD0288
	public double get_duration() { }

	// RVA: 0x2BD02C8 Offset: 0x2BD02C8 VA: 0x2BD02C8
	public void Evaluate() { }

	// RVA: 0x2BD0308 Offset: 0x2BD0308 VA: 0x2BD0308
	public void Play() { }

	// RVA: 0x2BD0348 Offset: 0x2BD0348 VA: 0x2BD0348
	public void Stop() { }

	// RVA: 0x2BD0388 Offset: 0x2BD0388 VA: 0x2BD0388
	public void Pause() { }

	// RVA: 0x2BD03C8 Offset: 0x2BD03C8 VA: 0x2BD03C8
	public void RebuildGraph() { }

	// RVA: 0x2BD0408 Offset: 0x2BD0408 VA: 0x2BD0408 Slot: 4
	public Object GetReferenceValue(PropertyName id, out bool idValid) { }

	[NativeMethodAttribute] // RVA: 0xDDE768 Offset: 0xDDE768 VA: 0xDDE768
	// RVA: 0x2BD04BC Offset: 0x2BD04BC VA: 0x2BD04BC
	public Object GetGenericBinding(Object key) { }

	// RVA: 0x2BD0074 Offset: 0x2BD0074 VA: 0x2BD0074
	private DirectorWrapMode GetWrapMode() { }

	// RVA: 0x2BD01A0 Offset: 0x2BD01A0 VA: 0x2BD01A0
	private PlayableGraph GetGraphHandle() { }

	// RVA: 0x2BD015C Offset: 0x2BD015C VA: 0x2BD015C
	private ScriptableObject Internal_GetPlayableAsset() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDE7A0 Offset: 0xDDE7A0 VA: 0xDDE7A0
	// RVA: 0x2BD055C Offset: 0x2BD055C VA: 0x2BD055C
	public void add_stopped(Action<PlayableDirector> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDE7B0 Offset: 0xDDE7B0 VA: 0xDDE7B0
	// RVA: 0x2BD0600 Offset: 0x2BD0600 VA: 0x2BD0600
	public void remove_stopped(Action<PlayableDirector> value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDDE7C0 Offset: 0xDDE7C0 VA: 0xDDE7C0
	// RVA: 0x2BD06A4 Offset: 0x2BD06A4 VA: 0x2BD06A4
	private void SendOnPlayableDirectorPlay() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDDE7D0 Offset: 0xDDE7D0 VA: 0xDDE7D0
	// RVA: 0x2BD0708 Offset: 0x2BD0708 VA: 0x2BD0708
	private void SendOnPlayableDirectorPause() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDDE7E0 Offset: 0xDDE7E0 VA: 0xDDE7E0
	// RVA: 0x2BD076C Offset: 0x2BD076C VA: 0x2BD076C
	private void SendOnPlayableDirectorStop() { }

	// RVA: 0x2BD0464 Offset: 0x2BD0464 VA: 0x2BD0464 Slot: 5
	private Object GetReferenceValue_Injected(ref PropertyName id, out bool idValid) { }

	// RVA: 0x2BD050C Offset: 0x2BD050C VA: 0x2BD050C
	private void GetGraphHandle_Injected(out PlayableGraph ret) { }
}

// Namespace: 
