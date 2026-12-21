// namespace: (global)
// kind: class
// source: dump.cs lines 517505-517560

public class NewsFeedController : MonoBehaviour // TypeDefIndex: 10130
{
	// Fields
	private DateTime dateTime; // 0x18
	public GameObject LoadingPanel; // 0x20
	public GameObject LoadingPanelSpinners; // 0x28
	public Text LoadingPanelText; // 0x30
	public Button LoadingPanelRetryButton; // 0x38
	public GameObject NewsFeedContainer; // 0x40
	public GameObject NewsFeedViewPort; // 0x48
	public GameObject newsFeedMessageContent; // 0x50
	private string infoRowText; // 0x58
	private string infoRowTextUpdate; // 0x60
	private string infoRowVideo; // 0x68
	private string loadMoreButton; // 0x70

	// Methods

	// RVA: 0x129C8F4 Offset: 0x129C8F4 VA: 0x129C8F4
	public void SetUpReferences(GameObject modal) { }

	// RVA: 0x129CB54 Offset: 0x129CB54 VA: 0x129CB54
	public void ToggleLoadingScreen(bool toggle) { }

	// RVA: 0x129CB74 Offset: 0x129CB74 VA: 0x129CB74
	public void GetNewsFeedData() { }

	// RVA: 0x129CD3C Offset: 0x129CD3C VA: 0x129CD3C
	public void GetNewsFeedDataCallBack(UnityWebRequest response) { }

	// RVA: 0x129E540 Offset: 0x129E540 VA: 0x129E540
	public void ShowRetryPanel() { }

	// RVA: 0x129E5B0 Offset: 0x129E5B0 VA: 0x129E5B0
	public void HideRetryPanel() { }

	// RVA: 0x129D430 Offset: 0x129D430 VA: 0x129D430
	public void generateNewsFeed(DateTime dateTime, GameObject modal) { }

	// RVA: 0x129E6BC Offset: 0x129E6BC VA: 0x129E6BC
	public void OpenPage(string VideoUrl) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5C390 Offset: 0xE5C390 VA: 0xE5C390
	// RVA: 0x129E630 Offset: 0x129E630 VA: 0x129E630
	private IEnumerator getImage(Image setImage, Image loaderImage, string getUrl = "http://visualise.com/wp-content/uploads/2015/07/news-thumbnail-youtube-1020x620-c-default.jpg") { }

	// RVA: 0x129E6F4 Offset: 0x129E6F4 VA: 0x129E6F4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C3F4 Offset: 0xE5C3F4 VA: 0xE5C3F4
	// RVA: 0x129E7C4 Offset: 0x129E7C4 VA: 0x129E7C4
	private void <SetUpReferences>b__9_0() { }
}

// Namespace: 
[Serializable]
