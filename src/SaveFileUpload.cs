using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class SaveFileUpload
{
	private sealed class _003CUploadCloudSave_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int LocalSlotNum;

		public SaveFileUpload _003C_003E4__this;

		public string filename;

		public int CloudSlotNum;

		private string _003Czip_003E5__2;

		private UnityWebRequest _003Cupload_003E5__3;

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

		public _003CUploadCloudSave_003Ed__2(int _003C_003E1__state)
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

	private sealed class _003CUploadFile_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int LocalSlotNum;

		public string filename;

		public int CloudSlotNum;

		private UnityWebRequest _003Cupload_003E5__2;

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

		public _003CUploadFile_003Ed__3(int _003C_003E1__state)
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

	private sealed class _003CUploadTicketFile_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<SignedUrlPassBack> signedURLS;

		public SaveFileUpload _003C_003E4__this;

		public bool silentUpload;

		private bool _003CshouldUploadLogFile_003E5__2;

		private Coroutine _003Cpart2_003E5__3;

		private Coroutine _003Cpart3_003E5__4;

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

		public _003CUploadTicketFile_003Ed__5(int _003C_003E1__state)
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

	private sealed class _003CUploadPart_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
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

		public _003CUploadPart_003Ed__6(int _003C_003E1__state)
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

	private sealed class _003CUploadBetaFile_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int LocalSlotNum;

		public int TicketID;

		public string filename;

		public bool isHealthCheckError;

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

		public _003CUploadBetaFile_003Ed__8(int _003C_003E1__state)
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

	private sealed class _003CUploadBetaFile20_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int LocalSlotNum;

		public string filename;

		public int TicketID;

		private UnityWebRequest _003Cupload_003E5__2;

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

		public _003CUploadBetaFile20_003Ed__9(int _003C_003E1__state)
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

	public void StartUpload(string filename, int CloudSlotNum, int LocalSlotNum)
	{
		throw null;
	}

	public string CreateZipForSave(int slot)
	{
		throw null;
	}

	public IEnumerator UploadCloudSave(string filename, int CloudSlotNum, int LocalSlotNum)
	{
		throw null;
	}

	public IEnumerator UploadFile(string filename, int CloudSlotNum, int LocalSlotNum)
	{
		throw null;
	}

	public void StartTicketFileUpload(List<SignedUrlPassBack> signedURLS, bool silentUpload = false)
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

	public void StartBetaFileUpload(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = false)
	{
		throw null;
	}

	public IEnumerator UploadBetaFile(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = false)
	{
		throw null;
	}

	public IEnumerator UploadBetaFile20(string filename, int LocalSlotNum, int TicketID, bool isHealthCheckError = false)
	{
		throw null;
	}

	public SaveFileUpload()
	{
		throw null;
	}
}
