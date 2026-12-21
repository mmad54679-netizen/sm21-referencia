using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SaveLoadScreen : MonoBehaviour
{
	private enum Tabs
	{
		Local,
		Cloud
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__26_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003Cinit_003Eb__26_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public SaveLoadScreen _003C_003E4__this;

		public GameObject CloudTabButton;

		public GameObject LocalTabButton;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CSetupNavBar_003Eb__0()
		{
			throw null;
		}

		internal void _003CSetupNavBar_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003CRepositionSaveSlotsToTop_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private GameObject _003CScrollView_003E5__2;

		object IEnumerator<object>.Current
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				throw null;
			}
		}

		public _003CRepositionSaveSlotsToTop_003Ed__34(int _003C_003E1__state)
		{
			throw null;
		}

		void IDisposable.Dispose()
		{
			throw null;
		}

		private bool MoveNext()
		{
			throw null;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass41_0
	{
		public int slotNum;

		public SaveLoadScreen _003C_003E4__this;

		public bool showConfirmOnLoad;

		public Dictionary<int, SaveMetadata> metaData;

		public GameObject saveClonePanel;

		public _003C_003Ec__DisplayClass41_0()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__1()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__2()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__3()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__6()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__4()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaData19_003Eb__5()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass43_0
	{
		public int slotNum;

		public _003C_003Ec__DisplayClass43_0()
		{
			throw null;
		}

		internal void _003CdrawEmptyMetaData_003Eb__0()
		{
			throw null;
		}

		internal void _003CdrawEmptyMetaData_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public int id;

		public GameObject Panel;

		public Dictionary<int, SaveMetadata> metaData;

		public ScrollRect ScrollView;

		public _003C_003Ec__DisplayClass46_0()
		{
			throw null;
		}

		internal void _003CdeleteSave19_003Eb__0()
		{
			throw null;
		}

		internal void _003CdeleteSave19_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public int slotNum;

		public _003C_003Ec__DisplayClass49_0()
		{
			throw null;
		}

		internal void _003CDrawFilledSlotMetaDataForRepairedSave_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public int slotNum;

		public _003C_003Ec__DisplayClass50_0()
		{
			throw null;
		}

		internal void _003CdrawEmptyMetaDataForRepairedSave_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass53_0
	{
		public SaveLoadScreen _003C_003E4__this;

		public int slotNum;

		public GameObject Panel;

		public _003C_003Ec__DisplayClass53_0()
		{
			throw null;
		}

		internal void _003CDrawCloudMetaData_003Eb__0()
		{
			throw null;
		}

		internal void _003CDrawCloudMetaData_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public int id;

		public SaveLoadScreen _003C_003E4__this;

		public GameObject Panel;

		public ScrollRect ScrollView;

		public _003C_003Ec__DisplayClass55_0()
		{
			throw null;
		}

		internal void _003CdeleteCloudSave_003Eb__0()
		{
			throw null;
		}

		internal void _003CdeleteCloudSave_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass56_0
	{
		public int cloudSlotNum;

		public _003C_003Ec__DisplayClass56_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass56_1
	{
		public int slotNum;

		public _003C_003Ec__DisplayClass56_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass56_1()
		{
			throw null;
		}

		internal void _003CShowLocalSlotsForCloudDownload_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass58_0
	{
		public SaveLoadScreen _003C_003E4__this;

		public int slotNum;

		public _003C_003Ec__DisplayClass58_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass58_1
	{
		public int cloudSlotNum;

		public _003C_003Ec__DisplayClass58_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass58_1()
		{
			throw null;
		}

		internal void _003CSelectCloudSlot4LocalSave_003Eb__0()
		{
			throw null;
		}
	}

	public Text VIPTitle;

	public Text VIPAdfree;

	public Text VIPExtraSlot;

	public Text VIPDoubleRewards;

	public Button VIPBtn;

	public Text VIPBtnPrice;

	public Text VIPplusTitle;

	public Text VIPplusAdfree;

	public Text VIPplusExtraSlot;

	public Text VIPplusDoubleRewards;

	public Text VIPplusCredits;

	public Text VIPplusManagerPoint;

	public Button VIPplusBtn;

	public Text VIPplusBtnPrice;

	public static SaveLoadScreen instance;

	private static GameObject ModalPanel;

	private static GameObject screen;

	private static GameObject CloudSlotContainer;

	private static GameObject SaveSlotContainer;

	private static GameObject overwritePanel;

	private static GameObject NavBar;

	private static bool isNewGame;

	private static bool isLoadGame;

	private Tabs currentTab;

	private int CloudSaveCount;

	private void Awake()
	{
		throw null;
	}

	public static void init(bool newGame, bool loadGame)
	{
		throw null;
	}

	public void drawSaveSlots()
	{
		throw null;
	}

	private void HandleNewSaveButton()
	{
		throw null;
	}

	private void NewCareerPicker()
	{
		throw null;
	}

	private void TranslateVIPElemets()
	{
		throw null;
	}

	private void SetVIPOnClickAndPrices()
	{
		throw null;
	}

	private void SetupNavBar()
	{
		throw null;
	}

	private void SwitchTabs(Tabs SelectedTab)
	{
		throw null;
	}

	private IEnumerator RepositionSaveSlotsToTop()
	{
		throw null;
	}

	private void StartNewCareer(int selectedSlot)
	{
		throw null;
	}

	private void TakeUserBackToStartScreen()
	{
		throw null;
	}

	private static void SelectSlot(int selectedSlot)
	{
		throw null;
	}

	private static void LaunchNewCareer()
	{
		throw null;
	}

	public static void SelectSlotAndStartNewGame(int selectedSlot)
	{
		throw null;
	}

	private static void removeOldRows(GameObject Container)
	{
		throw null;
	}

	public void DrawFilledSlotMetaData19(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel)
	{
		throw null;
	}

	private static void LoadUsersSaveFile(int slotNum)
	{
		throw null;
	}

	public static void drawEmptyMetaData(GameObject Panel, int slotNum)
	{
		throw null;
	}

	public static void DrawEmptySlotForChina(GameObject Panel, int slotNum)
	{
		throw null;
	}

	private static void setButtonsActive(bool active, Dictionary<int, SaveMetadata> metaData)
	{
		throw null;
	}

	private static void deleteSave19(int id, Dictionary<int, SaveMetadata> metaData, GameObject Panel)
	{
		throw null;
	}

	private static void resetSaveGameSlotAfterDelete(GameObject Slot, int SlotNum)
	{
		throw null;
	}

	public void DrawSlotSelectForRepairedSave()
	{
		throw null;
	}

	public void DrawFilledSlotMetaDataForRepairedSave(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel)
	{
		throw null;
	}

	public void drawEmptyMetaDataForRepairedSave(GameObject Panel, int slotNum)
	{
		throw null;
	}

	public void DrawCloudSaveSlots(Dictionary<int, SaveMetadata> metaData)
	{
		throw null;
	}

	public void DrawCloudMetaData(int slotNum, SaveMetadata metaData, GameObject saveClonePanel, GameObject saveLoadScreen)
	{
		throw null;
	}

	public void drawEmptyCloudMetaData(GameObject saveClonePanel, int slotNum)
	{
		throw null;
	}

	public void deleteCloudSave(int id, GameObject Panel)
	{
		throw null;
	}

	public void ShowLocalSlotsForCloudDownload(int cloudSlotNum)
	{
		throw null;
	}

	private void resetCloudSlotAfterDelete(GameObject Panel, int slotNum)
	{
		throw null;
	}

	private void SelectCloudSlot4LocalSave(int slotNum)
	{
		throw null;
	}

	private void StartFileUpload(int slotNum, int cloudSlotNum)
	{
		throw null;
	}

	public static void FinaliseFileUpload()
	{
		throw null;
	}

	public SaveLoadScreen()
	{
		throw null;
	}

	private void _003CSetVIPOnClickAndPrices_003Eb__31_0()
	{
		throw null;
	}

	private void _003CSetVIPOnClickAndPrices_003Eb__31_1()
	{
		throw null;
	}
}
