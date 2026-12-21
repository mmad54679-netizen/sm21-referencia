// namespace: (global)
// kind: class
// source: dump.cs lines 459764-459823

public class AudioController : MonoBehaviour // TypeDefIndex: 8890
{
	// Fields
	public AudioClip currentSongPlaying; // 0x18
	public AudioClip buttonOnclick; // 0x20
	public AudioClip playerDrop; // 0x28
	public AudioClip modalShow; // 0x30
	public bool menuBackgroundOn; // 0x38
	public int menuBackgroundCount; // 0x3C
	public AudioSource audioSource; // 0x40
	public static AudioController Instance; // 0x0
	private int[] NumberArray; // 0x48
	public List<int> list; // 0x50
	public int Songplaying; // 0x58
	public int SongToPlay; // 0x5C

	// Methods

	// RVA: 0x1346604 Offset: 0x1346604 VA: 0x1346604
	private void Awake() { }

	// RVA: 0x1346718 Offset: 0x1346718 VA: 0x1346718
	public int GetrandomNumberUnique() { }

	// RVA: 0x13467F0 Offset: 0x13467F0 VA: 0x13467F0
	public AudioClip LoadInSong(int value) { }

	// RVA: 0x13468C0 Offset: 0x13468C0 VA: 0x13468C0
	public string getAudioClipName(int value) { }

	// RVA: 0x1346928 Offset: 0x1346928 VA: 0x1346928
	private void Update() { }

	// RVA: 0x13469BC Offset: 0x13469BC VA: 0x13469BC
	public void PlayButtonOnclick() { }

	// RVA: 0x1346A38 Offset: 0x1346A38 VA: 0x1346A38
	public void PlayTacticsPlayerDrop() { }

	// RVA: 0x1346AB4 Offset: 0x1346AB4 VA: 0x1346AB4
	public void PlayModalShow() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4D7B8 Offset: 0xE4D7B8 VA: 0xE4D7B8
	// RVA: 0x1346B30 Offset: 0x1346B30 VA: 0x1346B30
	public static IEnumerator FadeOut(AudioSource audioSource, float FadeTime) { }

	// RVA: 0x1346BDC Offset: 0x1346BDC VA: 0x1346BDC
	public void ChangeStateForAdvert(bool adShowing) { }

	// RVA: 0x1346C4C Offset: 0x1346C4C VA: 0x1346C4C
	public void changeVolume(bool volume) { }

	// RVA: 0x1346C98 Offset: 0x1346C98 VA: 0x1346C98
	public void LoadBackgroundMusic(AudioController.SoundToPlay sound) { }

	// RVA: 0x1346E04 Offset: 0x1346E04 VA: 0x1346E04
	public void .ctor() { }
}

// Namespace: 
