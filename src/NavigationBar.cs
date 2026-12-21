using UnityEngine;

public class NavigationBar : MonoBehaviour
{
	private RectTransform navBarCanvas;

	private bool transitionRequired;

	private bool runOnlyOnce;

	private int selectedTab;

	private int tabCount;

	private RectTransform[] tabs;

	private float t1;

	private float t2;

	private float animateTime;

	private RectTransform sliderPanel;

	private float sliderPanelSnapToPos;

	private float sliderPanelCurrentPos;

	private bool sliderPanelOverride;

	private bool initialSetup;

	private ScreenGroupHorizontal screenGroup;

	public static NavigationBar instance;

	private void Awake()
	{
		throw null;
	}

	public void ChangeScreenGroup(ScreenGroupHorizontal newScreenGroup, int index)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void SetupTabs(int tab, bool snapToTab = false)
	{
		throw null;
	}

	public void SelectTab(int tab, bool snapToTab)
	{
		throw null;
	}

	public void MoveSliderManually(float newXPercent)
	{
		throw null;
	}

	public void StopMovingSliderManually()
	{
		throw null;
	}

	private void UpdateBackgroundSlider()
	{
		throw null;
	}

	public NavigationBar()
	{
		throw null;
	}
}
