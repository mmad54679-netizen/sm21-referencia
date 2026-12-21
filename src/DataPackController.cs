using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class DataPackController : MonoBehaviour
{
	private sealed class _003CGetNamePackList_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackController _003C_003E4__this;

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

		public _003CGetNamePackList_003Ed__13(int _003C_003E1__state)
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

	private sealed class _003CChangeNamePackCoroutine_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackModal dataPackModal;

		public DataPackController _003C_003E4__this;

		public int packID;

		public string packName;

		public string packURL;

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

		public _003CChangeNamePackCoroutine_003Ed__14(int _003C_003E1__state)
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

	private sealed class _003CReloadNamePack_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackController _003C_003E4__this;

		private int _003CpackID_003E5__2;

		private string _003CpackName_003E5__3;

		private string _003CpackURL_003E5__4;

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

		public _003CReloadNamePack_003Ed__17(int _003C_003E1__state)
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

	private sealed class _003CChangeNamePack_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int packID;

		public DataPackController _003C_003E4__this;

		public string packName;

		public string packURL;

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

		public _003CChangeNamePack_003Ed__24(int _003C_003E1__state)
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

	private sealed class _003CDownloadAndLoadDataPack_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackController _003C_003E4__this;

		public int packId;

		public string packName;

		public string packURL;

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

		public _003CDownloadAndLoadDataPack_003Ed__27(int _003C_003E1__state)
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

	public static DataPackController instance;

	private DataPackModal modal;

	private DataPackState dataPackState;

	private DataPackDownloader dataPackDownloader;

	private int _003CLoadedDataPackId_003Ek__BackingField;

	public int LoadedDataPackId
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

	private void Init()
	{
		throw null;
	}

	public static DataPackController GetInstance()
	{
		throw null;
	}

	public void ApplyDefaultDataPack()
	{
		throw null;
	}

	public bool ShouldForceDataPackSelection()
	{
		throw null;
	}

	public IEnumerator GetNamePackList()
	{
		throw null;
	}

	public IEnumerator ChangeNamePackCoroutine(int packID, string packName, string packURL, DataPackModal dataPackModal = null)
	{
		throw null;
	}

	private void ShowLoadingScreen()
	{
		throw null;
	}

	public void SearchDataPack(string searchText, DataPackModal dataPackModal)
	{
		throw null;
	}

	public IEnumerator ReloadNamePack()
	{
		throw null;
	}

	public void Print()
	{
		throw null;
	}

	public bool IsCorrectDataPackLoaded()
	{
		throw null;
	}

	public bool IsDataPackOutOfDate()
	{
		throw null;
	}

	public string GetSelectedDataPackName()
	{
		throw null;
	}

	private void GetNamePackListCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void SearchDataPackCallback(UnityWebRequest response)
	{
		throw null;
	}

	private IEnumerator ChangeNamePack(int packID, string packName, string packURL)
	{
		throw null;
	}

	public void ApplyDFLPack()
	{
		throw null;
	}

	private bool IsDataPackIdValid(int packId)
	{
		throw null;
	}

	private IEnumerator DownloadAndLoadDataPack(int packId, string packName, string packURL)
	{
		throw null;
	}

	private void OnChangeNamePackSuccess(int packId, string packName, string packURL)
	{
		throw null;
	}

	private void HideLoadingScreen()
	{
		throw null;
	}

	private void OnChangeNamePackError()
	{
		throw null;
	}

	public DataPackController()
	{
		throw null;
	}
}
