using System;
using System.Collections;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal static class Callbacks
{
	internal delegate void ShowUICallbackInternal(CommonErrorStatus.UIStatus status, IntPtr data);

	internal enum Type
	{
		Permanent,
		Temporary
	}

	private sealed class _003C_003Ec__DisplayClass2_0<T> where T : BaseReferenceHolder
	{
		public Func<IntPtr, T> conversionFunction;

		public Action<T> callback;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal void _003CToIntPtr_003Eb__0(IntPtr result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass3_0<T, P> where P : BaseReferenceHolder
	{
		public Func<IntPtr, P> conversionFunction;

		public Action<T, P> callback;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}

		internal void _003CToIntPtr_003Eb__0(T param1, IntPtr param2)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0<T>
	{
		public Action<T> toInvokeOnGameThread;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__0(T result)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_1<T>
	{
		public T result;

		public _003C_003Ec__DisplayClass12_0<T> CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass12_1()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_0<T1, T2>
	{
		public Action<T1, T2> toInvokeOnGameThread;

		public _003C_003Ec__DisplayClass13_0()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__0(T1 result1, T2 result2)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass13_1<T1, T2>
	{
		public T1 result1;

		public T2 result2;

		public _003C_003Ec__DisplayClass13_0<T1, T2> CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass13_1()
		{
			throw null;
		}

		internal void _003CAsOnGameThreadCallback_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003C_002Ecctor_003Eb__16_0(CommonErrorStatus.UIStatus status)
		{
			throw null;
		}
	}

	internal static readonly Action<CommonErrorStatus.UIStatus> NoopUICallback;

	internal static IntPtr ToIntPtr<T>(Action<T> callback, Func<IntPtr, T> conversionFunction) where T : BaseReferenceHolder
	{
		throw null;
	}

	internal static IntPtr ToIntPtr<T, P>(Action<T, P> callback, Func<IntPtr, P> conversionFunction) where P : BaseReferenceHolder
	{
		throw null;
	}

	internal static IntPtr ToIntPtr(Delegate callback)
	{
		throw null;
	}

	internal static T IntPtrToTempCallback<T>(IntPtr handle) where T : class
	{
		throw null;
	}

	private static T IntPtrToCallback<T>(IntPtr handle, bool unpinHandle) where T : class
	{
		throw null;
	}

	internal static T IntPtrToPermanentCallback<T>(IntPtr handle) where T : class
	{
		throw null;
	}

	internal static void InternalShowUICallback(CommonErrorStatus.UIStatus status, IntPtr data)
	{
		throw null;
	}

	internal static void PerformInternalCallback(string callbackName, Type callbackType, IntPtr response, IntPtr userData)
	{
		throw null;
	}

	internal static void PerformInternalCallback<T>(string callbackName, Type callbackType, T param1, IntPtr param2, IntPtr userData)
	{
		throw null;
	}

	internal static Action<T> AsOnGameThreadCallback<T>(Action<T> toInvokeOnGameThread)
	{
		throw null;
	}

	internal static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(Action<T1, T2> toInvokeOnGameThread)
	{
		throw null;
	}

	internal static void AsCoroutine(IEnumerator routine)
	{
		throw null;
	}

	internal static byte[] IntPtrAndSizeToByteArray(IntPtr data, UIntPtr dataLength)
	{
		throw null;
	}

	static Callbacks()
	{
		throw null;
	}
}
