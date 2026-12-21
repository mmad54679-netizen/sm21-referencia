// namespace: (global)
// kind: class
// source: dump.cs lines 510149-510232

public class MessageEditorController : MonoBehaviour // TypeDefIndex: 9913
{
	// Fields
	private string searchKey; // 0x18
	private int activeTitleIndex; // 0x20
	private int activeTextIndex; // 0x24

	// Methods

	// RVA: 0x136AB60 Offset: 0x136AB60 VA: 0x136AB60
	private void Start() { }

	// RVA: 0x136B28C Offset: 0x136B28C VA: 0x136B28C
	private void Update() { }

	// RVA: 0x136ADB0 Offset: 0x136ADB0 VA: 0x136ADB0
	private void OpenSearchPanel() { }

	// RVA: 0x136B7D4 Offset: 0x136B7D4 VA: 0x136B7D4
	private void OpenEditorPanel(string templateID) { }

	// RVA: 0x136C818 Offset: 0x136C818 VA: 0x136C818
	private void SwitchTab(GameObject editorPanel, int tabIndex = 0, DisplayTemplate template) { }

	// RVA: 0x136CBDC Offset: 0x136CBDC VA: 0x136CBDC
	private void ActivateDeactivateTab(GameObject tab, bool on = False) { }

	// RVA: 0x136CA24 Offset: 0x136CA24 VA: 0x136CA24
	private void ResetTabs(GameObject editorPanel) { }

	// RVA: 0x136C230 Offset: 0x136C230 VA: 0x136C230
	private void SetupBasicInfoTab(GameObject editorPanel, MessageTemplate template, DisplayTemplate displayTemplate) { }

	// RVA: 0x136CD10 Offset: 0x136CD10 VA: 0x136CD10
	private void SetUpStringPanel(GameObject optionsPanel, List<TextStringDictionary> stringDictionary, int activeStringIndex) { }

	// RVA: 0x136D52C Offset: 0x136D52C VA: 0x136D52C
	public void DeselectToggles(GameObject optionsPanel) { }

	// RVA: 0x136D64C Offset: 0x136D64C VA: 0x136D64C
	private int SetToggleIndex(GameObject optionsPanel, string panelName) { }

	// RVA: 0x136D1F4 Offset: 0x136D1F4 VA: 0x136D1F4
	private void SetUpStringOptions(GameObject optionPanel, List<string> strings) { }

	// RVA: 0x136C568 Offset: 0x136C568 VA: 0x136C568
	private void SetupResponsesTab(GameObject editorPanel, MessageTemplate template, DisplayTemplate displayTemplate) { }

	// RVA: 0x136BF20 Offset: 0x136BF20 VA: 0x136BF20
	private void SetUpTemplateTypes(GameObject editorPanel, MessageTemplate template) { }

	// RVA: 0x136D77C Offset: 0x136D77C VA: 0x136D77C
	private void SetUpResponsePanel(GameObject panel, bool toggleIsOn) { }

	// RVA: 0x136BCE4 Offset: 0x136BCE4 VA: 0x136BCE4
	private DisplayTemplate SetUpTemplateDisplay(MessageTemplate template) { }

	// RVA: 0x136D79C Offset: 0x136D79C VA: 0x136D79C
	public void SaveTemplate(MessageTemplate template) { }

	// RVA: 0x136D858 Offset: 0x136D858 VA: 0x136D858
	public void SetUpInformationPanel(GameObject infoPanel) { }

	// RVA: 0x136AC2C Offset: 0x136AC2C VA: 0x136AC2C
	public static void SetupMessageTemplateList() { }

	// RVA: 0x136D9A4 Offset: 0x136D9A4 VA: 0x136D9A4
	public void SaveMessageIntoJSON(MessageTemplate template) { }

	// RVA: 0x136C0AC Offset: 0x136C0AC VA: 0x136C0AC
	private void PreviewTemplate(DisplayTemplate template) { }

	// RVA: 0x136E284 Offset: 0x136E284 VA: 0x136E284
	private GameObject EnablePreviewScreen(MessageSubType screenType, GameObject MessageContainer) { }

	// RVA: 0x136E0F8 Offset: 0x136E0F8 VA: 0x136E0F8
	private void SetUpMessageHeader(DisplayTemplate template, GameObject headerPanel) { }

	// RVA: 0x136E3D4 Offset: 0x136E3D4 VA: 0x136E3D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A5E8 Offset: 0xE3A5E8 VA: 0xE3A5E8
