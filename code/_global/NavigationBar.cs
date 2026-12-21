// namespace: (global)
// kind: class
// source: dump.cs lines 541972-542022

public class NavigationBar : MonoBehaviour // TypeDefIndex: 10698
{
	// Fields
	private RectTransform navBarCanvas; // 0x18
	private bool transitionRequired; // 0x20
	private bool runOnlyOnce; // 0x21
	private int selectedTab; // 0x24
	private int tabCount; // 0x28
	private RectTransform[] tabs; // 0x30
	private float t1; // 0x38
	private float t2; // 0x3C
	private float animateTime; // 0x40
	private RectTransform sliderPanel; // 0x48
	private float sliderPanelSnapToPos; // 0x50
	private float sliderPanelCurrentPos; // 0x54
	private bool sliderPanelOverride; // 0x58
	private bool initialSetup; // 0x59
	private ScreenGroupHorizontal screenGroup; // 0x60
	public static NavigationBar instance; // 0x0

	// Methods

	// RVA: 0x129BF44 Offset: 0x129BF44 VA: 0x129BF44
	private void Awake() { }

	// RVA: 0x129C068 Offset: 0x129C068 VA: 0x129C068
	public void ChangeScreenGroup(ScreenGroupHorizontal newScreenGroup, int index) { }

	// RVA: 0x129C4F8 Offset: 0x129C4F8 VA: 0x129C4F8
	private void Update() { }

	// RVA: 0x129C110 Offset: 0x129C110 VA: 0x129C110
	private void SetupTabs(int tab, bool snapToTab = False) { }

	// RVA: 0x129C6B0 Offset: 0x129C6B0 VA: 0x129C6B0
	public void SelectTab(int tab, bool snapToTab) { }

	// RVA: 0x129C740 Offset: 0x129C740 VA: 0x129C740
	public void MoveSliderManually(float newXPercent) { }

	// RVA: 0x129C894 Offset: 0x129C894 VA: 0x129C894
	public void StopMovingSliderManually() { }

	// RVA: 0x129C580 Offset: 0x129C580 VA: 0x129C580
	private void UpdateBackgroundSlider() { }

	// RVA: 0x129C8D0 Offset: 0x129C8D0 VA: 0x129C8D0
	public void .ctor() { }
}

// Namespace: 
