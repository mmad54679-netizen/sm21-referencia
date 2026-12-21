// namespace: (global)
// kind: class
// source: dump.cs lines 472449-472534

public class ChallengeSceneController : MonoBehaviour // TypeDefIndex: 9201
{
	// Fields
	public static ChallengeSceneController.ChallengeCutScenes Current; // 0x0
	public ChallengeTrophy TrophyType; // 0x18
	private Action DoneCallback; // 0x20
	private bool PlayingSequence; // 0x28
	public GameObject[] CutSceneObjects; // 0x30
	public Camera Camera; // 0x38
	public MatchAudio MatchAudio; // 0x40
	public Sprite BronzeTrophy; // 0x48
	public Sprite SilverTrophy; // 0x50
	public Sprite GoldTrophy; // 0x58
	public static ChallengeSceneController instance; // 0x8
	public FixtureKitHelper kitHelper; // 0x60
	private PlayableDirector director; // 0x68
	public List<SeFixtureInfo.SePlayerInfo> playerInfo; // 0x70
	private bool playingCutscene; // 0x78
	public GameObject LoadingScreen; // 0x80
	public const float modelHeight = 1.8;

	// Methods

	// RVA: 0x12F34B8 Offset: 0x12F34B8 VA: 0x12F34B8
	private void Awake() { }

	// RVA: 0x12F3620 Offset: 0x12F3620 VA: 0x12F3620
	private void Start() { }

	// RVA: 0x12F3658 Offset: 0x12F3658 VA: 0x12F3658
	private void InitScene() { }

	// RVA: 0x12F3F0C Offset: 0x12F3F0C VA: 0x12F3F0C
	private string GetRewardString() { }

	// RVA: 0x12F4024 Offset: 0x12F4024 VA: 0x12F4024
	private void GiveReward(string rewardID) { }

	// RVA: 0x12F4158 Offset: 0x12F4158 VA: 0x12F4158
	private static void GiveRewardCallback(UnityWebRequest response) { }

	// RVA: 0x12F4364 Offset: 0x12F4364 VA: 0x12F4364
	public void Play(ChallengeSceneController.ChallengeCutScenes cut_scene, Action done) { }

	// RVA: 0x12F44E0 Offset: 0x12F44E0 VA: 0x12F44E0
	private void OnPlayableDirectorStopped(PlayableDirector director) { }

	// RVA: 0x12F4678 Offset: 0x12F4678 VA: 0x12F4678
	public void Stop() { }

	// RVA: 0x12F474C Offset: 0x12F474C VA: 0x12F474C
	public void CutSceneFinished() { }

	// RVA: 0x12F487C Offset: 0x12F487C VA: 0x12F487C
	public void ShowTransition() { }

	// RVA: 0x12F4908 Offset: 0x12F4908 VA: 0x12F4908
	private void PlaySequence(ChallengeSceneController.ChallengeCutScenes[] scenes, int current, Action done) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4FAFC Offset: 0xE4FAFC VA: 0xE4FAFC
	// RVA: 0x12F3D88 Offset: 0x12F3D88 VA: 0x12F3D88
	private IEnumerator PlayCutscene(ChallengeSceneController.ChallengeCutScenes cutscene, float delay, Action done) { }

	// RVA: 0x12F4578 Offset: 0x12F4578 VA: 0x12F4578
	private void ShowModal() { }

	// RVA: 0x12F4A3C Offset: 0x12F4A3C VA: 0x12F4A3C
	private void GetProgressImage(Image image) { }

	// RVA: 0x12F3958 Offset: 0x12F3958 VA: 0x12F3958
	private List<SeFixtureInfo.SePlayerInfo> CreatePlayerInfo() { }

	// RVA: 0x12F4CC4 Offset: 0x12F4CC4 VA: 0x12F4CC4
	private void SetupPrefab(GameObject playerInstance, float height) { }

	// RVA: 0x12F3E20 Offset: 0x12F3E20 VA: 0x12F3E20
	private void SetBannerText() { }

	// RVA: 0x12F4D80 Offset: 0x12F4D80 VA: 0x12F4D80
	public void .ctor() { }

	// RVA: 0x12F4E10 Offset: 0x12F4E10 VA: 0x12F4E10
	private static void .cctor() { }
}

// Namespace: 
