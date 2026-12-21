using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TacticsInstructionsScreen : MonoBehaviour
{
	public enum TeamInstructionTabs
	{
		Roles,
		General,
		Attack,
		Defence
	}

	public static TacticsInstructionsScreen Instance;

	private GameObject rolesContainer;

	private Dropdown captainDropdown;

	private Dropdown penaltyDropdown;

	private Dropdown freeKickLeftDropdown;

	private Dropdown freeKickRightDropdown;

	private Dropdown cornerLeftDropdown;

	private Dropdown cornerRightDropdown;

	private List<string> playerNames;

	private List<PlayerAttributes> playerAttributes;

	private GameObject generalInstructionContainer;

	private Dropdown widthDropdown;

	private Dropdown mentalityDropdown;

	private Dropdown tempoDropdown;

	private Dropdown creativityDropdown;

	private GameObject attackingContainer;

	private Dropdown passingDropdown;

	private Dropdown attStyleDropdown;

	private Dropdown forwardsDropdown;

	private Dropdown wingersDropdown;

	private Dropdown midfieldDropdown;

	private GameObject defenceContainer;

	private Dropdown pressingDropdown;

	private Dropdown tacklingDropdown;

	private Dropdown backlineDropdown;

	private bool initialised;

	public GameObject TacticsScreenPitch;

	public GameObject BottomBar;

	private void Awake()
	{
		throw null;
	}

	private void Start()
	{
		throw null;
	}

	public void SwitchTab(TeamInstructionTabs selectedTab)
	{
		throw null;
	}

	public void InitInsructionScreen()
	{
		throw null;
	}

	private void InitDropdowns()
	{
		throw null;
	}

	private void PlayerInstructionRoleChange(TacticsController.TacticsInstructionRole role, int lineupIndex)
	{
		throw null;
	}

	private void UpdatePitchInstructions()
	{
		throw null;
	}

	private void UpdatePitchDisplay()
	{
		throw null;
	}

	public void UpdatePitchCircles()
	{
		throw null;
	}

	private void SetDropdownBlocker()
	{
		throw null;
	}

	private byte GetDropDownAttribute(TacticsController.TacticsInstructionRole role)
	{
		throw null;
	}

	private void PopulateInstructionRoleRatings(TacticsController.TacticsInstructionRole role, GameObject dropDownList)
	{
		throw null;
	}

	private void ClearAllRoleDropdowns()
	{
		throw null;
	}

	private void PopulateRoleDropdowns()
	{
		throw null;
	}

	private void PopulateGeneralDropdowns()
	{
		throw null;
	}

	private void PopulateAttackingDropdowns()
	{
		throw null;
	}

	private void PopulateDefenceDropdowns()
	{
		throw null;
	}

	public void UpdateRoleDropdowns()
	{
		throw null;
	}

	public void UpdateGeneralAttDefDropdowns()
	{
		throw null;
	}

	public TacticsInstructionsScreen()
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_0()
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_1()
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_2()
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_3()
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_4(int player)
	{
		throw null;
	}

	private void _003CInitInsructionScreen_003Eb__32_5(int player)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_0(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_1(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_2(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_3(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_4(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_5(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_6()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_7()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_8()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_9()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_10()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_11()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_12(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_13(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_14(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_15(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_16()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_17()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_18()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_19()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_20(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_21(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_22(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_23(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_24()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_25()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_26()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_27()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_28(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_29(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_30(int _003Cp0_003E)
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_31()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_32()
	{
		throw null;
	}

	private void _003CInitDropdowns_003Eb__33_33()
	{
		throw null;
	}

	private void _003CPopulateGeneralDropdowns_003Eb__43_0(string i)
	{
		throw null;
	}

	private void _003CPopulateGeneralDropdowns_003Eb__43_1(string i)
	{
		throw null;
	}

	private void _003CPopulateGeneralDropdowns_003Eb__43_2(string i)
	{
		throw null;
	}

	private void _003CPopulateGeneralDropdowns_003Eb__43_3(string i)
	{
		throw null;
	}

	private void _003CPopulateAttackingDropdowns_003Eb__44_0(string i)
	{
		throw null;
	}

	private void _003CPopulateAttackingDropdowns_003Eb__44_1(string i)
	{
		throw null;
	}

	private void _003CPopulateAttackingDropdowns_003Eb__44_2(string i)
	{
		throw null;
	}

	private void _003CPopulateAttackingDropdowns_003Eb__44_3(string i)
	{
		throw null;
	}

	private void _003CPopulateDefenceDropdowns_003Eb__45_0(string i)
	{
		throw null;
	}

	private void _003CPopulateDefenceDropdowns_003Eb__45_1(string i)
	{
		throw null;
	}

	private void _003CPopulateDefenceDropdowns_003Eb__45_2(string i)
	{
		throw null;
	}

	private void _003CUpdateRoleDropdowns_003Eb__46_0(int player)
	{
		throw null;
	}

	private void _003CUpdateRoleDropdowns_003Eb__46_1(int player)
	{
		throw null;
	}
}
