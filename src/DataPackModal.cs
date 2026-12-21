using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

public class DataPackModal : MonoBehaviour
{
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public DataPackMetaData metaData;

		public DataPackModal _003C_003E4__this;

		public _003C_003Ec__DisplayClass32_0()
		{
			throw null;
		}

		internal void _003CDrawDataPackList_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public DataPackModal _003C_003E4__this;

		public DataPackMetaData metaData;

		public _003C_003Ec__DisplayClass33_0()
		{
			throw null;
		}

		internal void _003CDrawDataPackListRow_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnityAction _003C_003E9__33_0;

		public static UnityAction _003C_003E9__35_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CDrawDataPackListRow_003Eb__33_0()
		{
			throw null;
		}

		internal void _003CDrawCreateDataPackButton_003Eb__35_0()
		{
			throw null;
		}
	}

	private sealed class _003CDrawDataPackListRow_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackModal _003C_003E4__this;

		public DataPackMetaData metaData;

		public GameObject RowClone;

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

		public _003CDrawDataPackListRow_003Ed__33(int _003C_003E1__state)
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

	private JObject jsonData;

	private JObject topDataPackList;

	private Dictionary<int, float> packUsage;

	private Transform bottomPanel;

	private GameObject infoPanel;

	private GameObject helperRow;

	private GameObject scrollView;

	private GameObject fakeNamesPackBtn;

	private GameObject createPackButton;

	private GameObject loadingWaitGameObject;

	private GameObject loadingWaitGameObjectText;

	private GameObject loadingWaitGameObjectSpinners;

	private GameObject loadingWaitRetryButton;

	private GameObject dataPackDisclaimerText;

	private GameObject searchBar;

	private void Awake()
	{
		throw null;
	}

	public void DrawDataPackModal(bool allowedToClose, bool isNewGameFlow = false)
	{
		throw null;
	}

	public void DrawDataPackList(JObject jsonData)
	{
		throw null;
	}

	private void SaveTopPackInfo(JObject jsonData)
	{
		throw null;
	}

	private float GetDataPackUsage(int dataPackId)
	{
		throw null;
	}

	public void DrawDataPackSearchResults(JObject jsonData)
	{
		throw null;
	}

	public void DrawInternetConnectionError(long errorCode = -1L)
	{
		throw null;
	}

	public void CloseLoadingBar()
	{
		throw null;
	}

	public void ShowLoadingScreen()
	{
		throw null;
	}

	public void HideLoadingScreen()
	{
		throw null;
	}

	private void RetryConnection()
	{
		throw null;
	}

	private void InitUI()
	{
		throw null;
	}

	private void GetUIComponents()
	{
		throw null;
	}

	private void DrawDataPackModalText()
	{
		throw null;
	}

	private void MakeDataPackModalClosableOrUncloseable(bool allowedToClose)
	{
		throw null;
	}

	private void ClearList()
	{
		throw null;
	}

	private void ClearSearchBar()
	{
		throw null;
	}

	private void DrawDataPackList()
	{
		throw null;
	}

	private IEnumerator DrawDataPackListRow(GameObject RowClone, DataPackMetaData metaData)
	{
		throw null;
	}

	private void DrawFakeNamesDataPackButton()
	{
		throw null;
	}

	private void DrawCreateDataPackButton()
	{
		throw null;
	}

	private void DrawDataPackDisclaimerText()
	{
		throw null;
	}

	private void DrawDataPackSearchBar()
	{
		throw null;
	}

	private void ClearSearchAndDisplayTopPacks()
	{
		throw null;
	}

	public DataPackModal()
	{
		throw null;
	}

	private void _003CInitUI_003Eb__26_0()
	{
		throw null;
	}

	private void _003CDrawFakeNamesDataPackButton_003Eb__34_0()
	{
		throw null;
	}

	private void _003CDrawDataPackSearchBar_003Eb__37_0()
	{
		throw null;
	}

	private void _003CDrawDataPackSearchBar_003Eb__37_1()
	{
		throw null;
	}
}
