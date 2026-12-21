using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine.Networking;

public class AjaxRequestDupe
{
	public enum DataTitles
	{
		sendUpFailedRecoverItemTicket,
		buyNonIapItem,
		sendCrashReport,
		getS3SignedURL,
		sendFeedBack,
		sendSupportTicketReply,
		sendSupportTicket,
		retrieveSupportTickets,
		careerHistorySaveEntry,
		careerHistoryRetrieve,
		giveFreepack,
		consumeItem,
		managerLevelUp,
		claimDailyLogin,
		claimPreOrderBonus,
		newsFeedRetrieve,
		datapacksUpload,
		datapacksUploadURL,
		datapacksRetrieve,
		datapacksSearch,
		serverAuthFirebase,
		serverRetrieveData,
		serverSaveData,
		generic
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<string, object>, string> _003C_003E9__3_0;

		public static Func<KeyValuePair<string, object>, object> _003C_003E9__3_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal string _003CPostAsync_003Eb__3_0(KeyValuePair<string, object> entry)
		{
			throw null;
		}

		internal object _003CPostAsync_003Eb__3_1(KeyValuePair<string, object> entry)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CPostAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public Dictionary<string, object> postData;

		public AjaxRequestDupe _003C_003E4__this;

		public DataTitles linkType;

		public Dictionary<string, object> callBackedVars;

		public int timeoutLength;

		public AjaxRequestUnityWebRequestCallbackDupe callback;

		private Dictionary<string, object> _003CtempPayloadObj_003E5__2;

		private string _003CserverURL_003E5__3;

		private UnityWebRequest _003Cuwr_003E5__4;

		private TaskAwaiter<string> _003C_003Eu__1;

		private UnityWebRequest _003C_003E7__wrap4;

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

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public AjaxRequestDupe _003C_003E4__this;

		public Dictionary<string, object> tempLoad;

		public AjaxRequestUnityWebRequestCallbackDupe callback;

		public DataTitles linkType;

		public int timeoutLength;

		public Dictionary<string, object> callBackedVars;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}

		internal void _003CHandleSpecificError_003Eb__0()
		{
			throw null;
		}

		internal void _003CHandleSpecificError_003Eb__1()
		{
			throw null;
		}
	}

	public void Sync(int credits, Action<bool> callback)
	{
		throw null;
	}

	public bool isParseable(UnityWebRequest result)
	{
		throw null;
	}

	public Task<string> PostAsync(Dictionary<string, object> postData, AjaxRequestUnityWebRequestCallbackDupe callback, DataTitles linkType = DataTitles.generic, int timeoutLength = 30, Dictionary<string, object> callBackedVars = null)
	{
		throw null;
	}

	public string GetServerURL(DataTitles linkType)
	{
		throw null;
	}

	private string GetBuildTargetString()
	{
		throw null;
	}

	private void HandleSpecificError(Dictionary<string, object> tempLoad, DataTitles linkType, AjaxRequestUnityWebRequestCallbackDupe callback, UnityWebRequest response, int timeoutLength, Dictionary<string, object> callBackedVars = null)
	{
		throw null;
	}

	public AjaxRequestDupe()
	{
		throw null;
	}
}
