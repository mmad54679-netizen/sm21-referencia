using UnityEngine;
using UnityEngine.UI;

public class TacticsScreen : MonoBehaviour
{
	public enum BoostType
	{
		None,
		Fitness,
		Morale,
		Chemistry,
		Suspension,
		Injury
	}

	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public FormationPosData formationValues;

		public _003C_003Ec__DisplayClass47_0()
		{
			throw null;
		}

		internal bool _003CInitPlayersOnPitch_003Eb__0(TacticsGridSpace i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass48_0
	{
		public FormationPosData formationValues;

		public _003C_003Ec__DisplayClass48_0()
		{
			throw null;
		}

		internal bool _003CInitBlankSpaces_003Eb__0(FormationPosData p)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_0
	{
		public byte formationID;

		public TacticsScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass51_0()
		{
			throw null;
		}

		internal void _003CInitFormationPanel_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass51_1
	{
		public byte ID;

		public TacticsScreen _003C_003E4__this;

		public _003C_003Ec__DisplayClass51_1()
		{
			throw null;
		}

		internal void _003CInitFormationPanel_003Eb__1()
		{
			throw null;
		}
	}

	private GameObject modalPanel;

	private GameObject blankSpaceContainer;

	private GameObject posZones;

	private GameObject formationContainer;

	private GameObject subsContainer;

	private GameObject squadContainer;

	private GameObject formationSelectPanel;

	private GameObject saveFormationPanel;

	private GameObject saveFormationPlayerContainer;

	private GameObject saveInstructionContainer;

	private Button saveSlot1Btn;

	private Button saveSlot2Btn;

	private Button saveSlot3Btn;

	private Button formationPanelBtn;

	private GameObject playerRolesPanel;

	private Button playerRolesBtn;

	private Button autoPickBtn;

	private GameObject teamCohesion;

	public Text teamCohesionBeforeBoost;

	private GameObject instructionsScreen;

	private GameObject statsScreen;

	private Button instructionBtn;

	private Button StatsBtn;

	private Button saveFormationBtn;

	private Button boostsBtn;

	private GameObject boostPanel;

	private byte formationID;

	private byte widthStyle;

	private float menatalityValue;

	private float backlineValue;

	private int customFormationIDSelected;

	public static TacticsPlayer playerDragged;

	public static bool RolesMode;

	public static bool BoostsMode;

	public static BoostType CurrentBoostType;

	public Animator chemAnim;

	private bool initialised;

	private void Start()
	{
		throw null;
	}

	private void OnEnable()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void InitTacticsScreen()
	{
		throw null;
	}

	public void UpdateTacticsScreen()
	{
		throw null;
	}

	public void UpdateBoostsButtonValue()
	{
		throw null;
	}

	private void InitMainSceneTacticsScreen()
	{
		throw null;
	}

	private void InitMatchTacticsScreen()
	{
		throw null;
	}

	private void AutoPickTeam()
	{
		throw null;
	}

	private void InitPlayersOnPitch()
	{
		throw null;
	}

	private void InitBlankSpaces()
	{
		throw null;
	}

	private void InitSubs()
	{
		throw null;
	}

	private void InitSquad()
	{
		throw null;
	}

	private void InitFormationPanel()
	{
		throw null;
	}

	private void InitSaveFormationPanel()
	{
		throw null;
	}

	private void LoadCustomFormation(int formationID)
	{
		throw null;
	}

	private void DrawSaveFormationPlayers(int formationID, bool savedFormation = false)
	{
		throw null;
	}

	private void DrawSavedInstructions(cInstructions instructions)
	{
		throw null;
	}

	public void UpdateSoftSaveUI()
	{
		throw null;
	}

	public void UpdateFormationUI()
	{
		throw null;
	}

	private void UpdateSaveFormationBtns(int formationIDAssigned)
	{
		throw null;
	}

	private void ShowSaveFormationPanel()
	{
		throw null;
	}

	private void CloseAllPanels()
	{
		throw null;
	}

	private void ShowFormationPanel()
	{
		throw null;
	}

	public void ChangeFormation(byte formationID)
	{
		throw null;
	}

	public void UpdateTeamCohesion(bool triggerAnim)
	{
		throw null;
	}

	public void UpdatateOldTeamCohesion()
	{
		throw null;
	}

	private void ShowTeamInstructions()
	{
		throw null;
	}

	private void ShowStatsScreen()
	{
		throw null;
	}

	public void ReInitialiseTactics()
	{
		throw null;
	}

	private void ToggleRolesMode()
	{
		throw null;
	}

	private void SelectBoost(BoostType boost)
	{
		throw null;
	}

	private void ToggleBoostMode()
	{
		throw null;
	}

	private void SwitchBoostImage()
	{
		throw null;
	}

	public TacticsScreen()
	{
		throw null;
	}

	static TacticsScreen()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_0()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_1()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_2()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_3()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_4()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_5()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_6()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_7()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_8()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_9()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_10()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_11()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_12()
	{
		throw null;
	}

	private void _003CInitTacticsScreen_003Eb__41_13()
	{
		throw null;
	}

	private void _003CInitMatchTacticsScreen_003Eb__45_0()
	{
		throw null;
	}

	private void _003CInitMatchTacticsScreen_003Eb__45_1()
	{
		throw null;
	}

	private void _003CInitSaveFormationPanel_003Eb__52_0()
	{
		throw null;
	}

	private void _003CInitSaveFormationPanel_003Eb__52_1()
	{
		throw null;
	}

	private void _003CInitSaveFormationPanel_003Eb__52_2()
	{
		throw null;
	}

	private void _003CInitSaveFormationPanel_003Eb__52_3()
	{
		throw null;
	}

	private void _003CInitSaveFormationPanel_003Eb__52_4()
	{
		throw null;
	}
}
