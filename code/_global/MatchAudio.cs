// namespace: (global)
// kind: class
// source: dump.cs lines 445754-445825

public class MatchAudio : MonoBehaviour // TypeDefIndex: 8515
{
	// Fields
	public AudioClip[] audioClips; // 0x18
	private bool soundEnabled; // 0x20
	private bool playedMatchOutroSound; // 0x21
	private bool soundPaused; // 0x22
	private SeController seController; // 0x28
	private cSoccerEngine soccerEngine; // 0x30
	private float soundTime; // 0x38
	private List<MatchAudio.cMatchSound> matchSounds; // 0x40
	private float soundStart; // 0x48
	private bool crowdOn; // 0x4C
	private bool roarOn; // 0x4D
	private float VOLUME_BALL; // 0x50
	private float VOLUME_WHISTLE; // 0x54
	private float VOLUME_CROWD; // 0x58
	private float VOLUME_ROAR; // 0x5C
	private float VOLUME_JEER; // 0x60
	private AudioSource[] audioSources; // 0x68
	private static MatchAudio instance; // 0x0
	public bool ForceByReplay; // 0x70
	private int clipIndex; // 0x74

	// Properties
	public bool SoundEnabled { get; set; }
	public static MatchAudio Instance { get; }

	// Methods

	// RVA: 0x137FF48 Offset: 0x137FF48 VA: 0x137FF48
	public bool get_SoundEnabled() { }

	// RVA: 0x137FF50 Offset: 0x137FF50 VA: 0x137FF50
	public void set_SoundEnabled(bool value) { }

	// RVA: 0x137FF5C Offset: 0x137FF5C VA: 0x137FF5C
	public static MatchAudio get_Instance() { }

	// RVA: 0x137FFAC Offset: 0x137FFAC VA: 0x137FFAC
	private void Awake() { }

	// RVA: 0x13801B0 Offset: 0x13801B0 VA: 0x13801B0
	public void RegisterSeController(SeController seController, cSoccerEngine soccerEngine) { }

	// RVA: 0x13801B8 Offset: 0x13801B8 VA: 0x13801B8
	public bool PlaySound(MatchAudio.MatchAudioClip clipID, float volume = 1, bool loop = False) { }

	// RVA: 0x13803B8 Offset: 0x13803B8 VA: 0x13803B8
	public void StopCrowd() { }

	// RVA: 0x1380470 Offset: 0x1380470 VA: 0x1380470
	public void UpdateSound() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CD80 Offset: 0xE4CD80 VA: 0xE4CD80
	// RVA: 0x1380DD4 Offset: 0x1380DD4 VA: 0x1380DD4
	private IEnumerator StopPlayingCrowd() { }

	// RVA: 0x1380C64 Offset: 0x1380C64 VA: 0x1380C64
	public void SoundPause() { }

	// RVA: 0x1380CF0 Offset: 0x1380CF0 VA: 0x1380CF0
	public void SoundUnPause() { }

	// RVA: 0x1380E70 Offset: 0x1380E70 VA: 0x1380E70
	public void SoundStop() { }

	// RVA: 0x1380EEC Offset: 0x1380EEC VA: 0x1380EEC
	public void .ctor() { }
}

// Namespace: 
