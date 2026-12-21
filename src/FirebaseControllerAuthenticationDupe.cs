using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class FirebaseControllerAuthenticationDupe : MonoBehaviour
{
	[StructLayout(3)]
	private struct _003CValidateFirebaseUser_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public FirebaseControllerAuthenticationDupe _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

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

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public string token;

		public FirebaseControllerAuthenticationDupe _003C_003E4__this;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CGetFirebaseToken_003Eb__0(Task<string> task)
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CGetFirebaseToken_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public FirebaseControllerAuthenticationDupe _003C_003E4__this;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private TaskAwaiter _003C_003Eu__1;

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

	private sealed class _003CBeginLoadOfOtherAccount_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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

		public _003CBeginLoadOfOtherAccount_003Ed__8(int _003C_003E1__state)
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

	public static FirebaseControllerAuthenticationDupe Instance;

	public const int TokenCheckTimer = 45;

	public TokenStorage TokenStorage;

	public void Awake()
	{
		throw null;
	}

	public void AuthenticateUser()
	{
		throw null;
	}

	public void ValidateFirebaseUser()
	{
		throw null;
	}

	private void ValidateFirebaseUserCallback(UnityWebRequest response)
	{
		throw null;
	}

	public Task<string> GetFirebaseToken()
	{
		throw null;
	}

	public IEnumerator BeginLoadOfOtherAccount()
	{
		throw null;
	}

	public static void LogConsole(string log)
	{
		throw null;
	}

	public FirebaseControllerAuthenticationDupe()
	{
		throw null;
	}

	private void _003CValidateFirebaseUserCallback_003Eb__6_0()
	{
		throw null;
	}
}
