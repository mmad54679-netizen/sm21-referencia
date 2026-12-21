using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class CrashSubmit : MonoBehaviour
{
	private sealed class _003CUploadTicketFile_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<SignedUrlPassBack> signedURLS;

		public CrashSubmit _003C_003E4__this;

		public bool silentUpload;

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

		public _003CUploadTicketFile_003Ed__8(int _003C_003E1__state)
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

	private sealed class _003CUploadPart_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string signedUrl;

		public byte[] uploadData;

		public int partNum;

		public bool silentUpload;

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

		public _003CUploadPart_003Ed__9(int _003C_003E1__state)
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

	private Dictionary<string, object> tempsavedPostData;

	private bool onlyErrorLogNoSaveLocalSav;

	public void SubmitCrash(string report, string userComment, bool HasAlreadyUploaded, bool sendErrorLog, bool onlyErrorLogNoSave = false)
	{
		throw null;
	}

	public void SubmitCrashCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void GetS3SignedUrl(bool sendErrorLog, bool onlyErrorLogNoSave = false)
	{
		throw null;
	}

	public void GetS3SignedCrashTicketCallback(UnityWebRequest response)
	{
		throw null;
	}

	private void UpdateSubmitCrashSend(List<SignedUrlPassBack> SignedUrlList = null)
	{
		throw null;
	}

	public void StartTicketFileUploadNoSaves(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
	{
		throw null;
	}

	public IEnumerator UploadTicketFile(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
	{
		throw null;
	}

	private IEnumerator UploadPart(string signedUrl, byte[] uploadData, bool silentUpload, int partNum)
	{
		throw null;
	}

	public CrashSubmit()
	{
		throw null;
	}
}
