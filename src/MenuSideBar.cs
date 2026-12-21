using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuSideBar : MonoBehaviour
{
	public enum SecondSideBars
	{
		ClubTabs,
		FacilitiesTabs,
		CompTabs,
		TransferTabs,
		ShopTabs,
		SettingsTab,
		SearchTabs,
		OppClubTabs,
		CommunityTabs
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static InputField.OnValidateInput _003C_003E9__89_0;

		public static Func<GraphicRaycaster, bool> _003C_003E9__103_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal char _003CAwake_003Eb__89_0(string input, int chardIndex, char addedChar)
		{
			throw null;
		}

		internal bool _003CToggleAllRaycasters_003Eb__103_0(GraphicRaycaster i)
		{
			throw null;
		}
	}

	public float secondsTakenToOpen;

	public float easing;

	public float slideOffset;

	public float minScale;

	private Camera sideBarCamera;

	private GraphicRaycaster sideBarRaycaster;

	private bool _003CShowing_003Ek__BackingField;

	private Camera menuCamera;

	private CameraViewportOffsetter menuViewportOffsetter;

	private bool gotFacilitiesCamera;

	private bool arrowLeft;

	private Camera facilitiesCamera;

	private CameraViewportOffsetter facilitiesViewportOffsetter;

	private CameraViewportOffsetter facilitiesOverlayViewportOffsetter;

	private Vector3 menuCameraPosition;

	private GraphicRaycaster[] gameCanvasRaycasters;

	private GraphicRaycaster[] overlayCanvasRaycasters;

	private GraphicRaycaster[] backgroundCanvasRaycasters;

	private bool[] gameCanvasRaycasterStates;

	private bool[] overlayCanvasRaycasterStates;

	private bool[] backgroundCanvasRaycasterStates;

	private Rect viewPortValidRect;

	private float t;

	private bool doneMoving;

	private RectTransform sideBarRect;

	private Vector2 sideBarIndent;

	private Vector2 sideBarPosition;

	private Vector3 sideBarScale;

	public static MenuSideBar instance;

	private bool _003CNavBarHasBeenSetUp_003Ek__BackingField;

	private const int CLUB_TAB_DISPLAY = 1;

	private const int FACILITIES_TAB_DISPLAY = 2;

	private const int COMPETITIONS_TAB_DISPLAY = 3;

	private const int TRANSFERS_TAB_DISPLAY = 4;

	private const int SEARCH_TAB_DISPLAY = 5;

	private const int COMMUNITY_TAB_DISPLAY = 6;

	private const int SHOP_TAB_DISPLAY = 7;

	private const int SETTINGS_TAB_DISPLAY = 8;

	private const int OPP_CLUB_TAB_DISPLAY = 9;

	public static Dictionary<SecondSideBars, GameObject> secondSideBars;

	public SecondSideBars currentSideBar;

	public Button closeBtn;

	public GameObject homeBtn;

	public GameObject tacticsBtn;

	public GameObject domesticcupBtn;

	public GameObject contcupBtn;

	public GameObject transfersBtn;

	public GameObject shopBtn;

	public Button settingsBtn;

	public GameObject settingsBlob;

	public GameObject searchBtn;

	public GameObject squadBtn;

	public GameObject scheduleBtn;

	public GameObject financeBtn;

	public GameObject managerBtn;

	public GameObject trainingBtn;

	public GameObject scoutingBtn;

	public GameObject youthBtn;

	public GameObject stadiumBtn;

	public GameObject clubzoneBtn;

	public Sprite homeImg;

	public Sprite tacticsImg;

	public Sprite competitionsImg;

	public Sprite transfersImg;

	public Sprite shopImg;

	public Sprite managerImg;

	public Sprite searchImg;

	public Sprite squadImg;

	public Sprite scheduleImg;

	public Sprite financeImg;

	public Sprite trainingImg;

	public Sprite scoutingImg;

	public Sprite youthImg;

	public Sprite stadiumImg;

	public Sprite clubzoneImg;

	public Sprite leagueImg;

	public Sprite domesticcupImg;

	public Sprite contcupImg;

	private Image topbarimg;

	private Image topbarArrow;

	public GameObject leagueBtn;

	public GameObject LastButtonClicked;

	private bool reenabledRaycasters;

	public bool Showing
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public bool NavBarHasBeenSetUp
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SideBarArrowSwap()
	{
		throw null;
	}

	public void ToggleSideBar(bool instant = false)
	{
		throw null;
	}

	public void SetupNavBar()
	{
		throw null;
	}

	public void DrawCompTabs(int countryID, int leagueID)
	{
		throw null;
	}

	public void HideSideBarTabsForOutsideClub()
	{
		throw null;
	}

	public void PostMatchDesktopSideBar()
	{
		throw null;
	}

	public void ToggleSideBarContinueClick(int screenID)
	{
		throw null;
	}

	public void HighlightSelectedButton(GameObject button)
	{
		throw null;
	}

	public void UnSelectButton(GameObject lastButtonClicked)
	{
		throw null;
	}

	public void GoToFacility(FacilitySection.Type type)
	{
		throw null;
	}

	public void UpdateSupportBlobImages(bool hideBlobs = false)
	{
		throw null;
	}

	public void ToggleAllRaycasters(bool toggleOn)
	{
		throw null;
	}

	public MenuSideBar()
	{
		throw null;
	}

	static MenuSideBar()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_0()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_1()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_2()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_3()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_4()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_5()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_6()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_7()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_8()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_9()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_10()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_11()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_12()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_13()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_14()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_15()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_16()
	{
		throw null;
	}

	private void _003CSetupNavBar_003Eb__93_17()
	{
		throw null;
	}
}
