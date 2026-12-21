using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class CrashSubmitSilent : MonoBehaviour
{
	private sealed class _003CUploadTicketFile_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<SignedUrlPassBack> signedURLS;

		public CrashSubmitSilent _003C_003E4__this;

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

	[StructLayout(3)]
	private struct _003CPostAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public AjaxRequest.DataTitles linkType;

		public Dictionary<string, object> postData;

		public int timeoutLength;

		public CrashSubmitSilent _003C_003E4__this;

		public AjaxRequestUnityWebRequestCallback callback;

		private string _003CserverURL_003E5__2;

		private UnityWebRequest _003Cuwr_003E5__3;

		private TaskAwaiter<string> _003C_003Eu__1;

		private UnityWebRequest _003C_003E7__wrap3;

		private TaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Dictionary<string, object> tempsavedPostData;

	private bool onlyErrorLogNoSaveLocalSav;

	public void SubmitCrash(string report, bool sendErrorLog)
	{
		throw null;
	}

	public void SubmitCrashCallback(UnityWebRequest response)
	{
		throw null;
	}

	public void GetS3SignedUrl(bool sendErrorLog)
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

	public Task<string> PostAsync(Dictionary<string, object> postData, AjaxRequestUnityWebRequestCallback callback, AjaxRequest.DataTitles linkType = AjaxRequest.DataTitles.generic, int timeoutLength = 30)
	{
		throw null;
	}

	public bool isParseable(UnityWebRequest result)
	{
		throw null;
	}

	public CrashSubmitSilent()
	{
		throw null;
	}
}
