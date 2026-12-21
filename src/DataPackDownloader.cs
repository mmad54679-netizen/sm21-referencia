using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class DataPackDownloader : MonoBehaviour
{
	private sealed class _003CDownloadAndLoadDataPack_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackDownloader _003C_003E4__this;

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

		public _003CDownloadAndLoadDataPack_003Ed__15(int _003C_003E1__state)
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

	private sealed class _003CDownloadDataPackThenCacheAndLoad_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DataPackDownloader _003C_003E4__this;

		private UnityWebRequest _003Cwww_003E5__2;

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

		public _003CDownloadDataPackThenCacheAndLoad_003Ed__17(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
			throw null;
		}

		void IEnumerator.Reset()
		{
			throw null;
		}
	}

	private const short DownloadTimeout = 120;

	private const string DataPackCachePath = "/DataPacks";

	private bool _003CIsDownloading_003Ek__BackingField;

	private bool _003CSuccess_003Ek__BackingField;

	private int packId;

	private string packName;

	private string packUrl;

	private string cacheDirectoryPath;

	public bool IsDownloading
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

	public bool Success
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

	private void Start()
	{
		throw null;
	}

	public IEnumerator DownloadAndLoadDataPack(int packId, string packName, string packURL)
	{
		throw null;
	}

	private void InitRequest()
	{
		throw null;
	}

	private IEnumerator DownloadDataPackThenCacheAndLoad()
	{
		throw null;
	}

	private void CacheDownloadedDataPack(string s)
	{
		throw null;
	}

	private void CreateDataPacksDirectoryIfRequired()
	{
		throw null;
	}

	private void ClearDataPacksDirectory()
	{
		throw null;
	}

	private void SaveDataPackToDisk(ref string s)
	{
		throw null;
	}

	public bool AttemptToLoadFromCache(int packId)
	{
		throw null;
	}

	public DataPackDownloader()
	{
		throw null;
	}
}
