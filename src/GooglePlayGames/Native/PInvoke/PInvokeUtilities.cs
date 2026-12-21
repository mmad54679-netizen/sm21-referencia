using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal static class PInvokeUtilities
{
	internal delegate UIntPtr OutStringMethod([In][Out] byte[] out_bytes, UIntPtr out_size);

	internal delegate UIntPtr OutMethod<T>([In][Out] T[] out_bytes, UIntPtr out_size);

	private sealed class _003CToEnumerable_003Ed__9<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Func<UIntPtr, T> getElement;

		public Func<UIntPtr, T> _003C_003E3__getElement;

		private UIntPtr size;

		public UIntPtr _003C_003E3__size;

		private ulong _003Ci_003E5__2;

		T IEnumerator<T>.Current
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

		public _003CToEnumerable_003Ed__9(int _003C_003E1__state)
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

		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}
	}

	private static readonly DateTime UnixEpoch;

	internal static HandleRef CheckNonNull(HandleRef reference)
	{
		throw null;
	}

	internal static bool IsNull(HandleRef reference)
	{
		throw null;
	}

	internal static bool IsNull(IntPtr pointer)
	{
		throw null;
	}

	internal static DateTime FromMillisSinceUnixEpoch(long millisSinceEpoch)
	{
		throw null;
	}

	internal static string OutParamsToString(OutStringMethod outStringMethod)
	{
		throw null;
	}

	internal static T[] OutParamsToArray<T>(OutMethod<T> outMethod)
	{
		throw null;
	}

	internal static IEnumerable<T> ToEnumerable<T>(UIntPtr size, Func<UIntPtr, T> getElement)
	{
		throw null;
	}

	internal static IEnumerator<T> ToEnumerator<T>(UIntPtr size, Func<UIntPtr, T> getElement)
	{
		throw null;
	}

	internal static UIntPtr ArrayToSizeT<T>(T[] array)
	{
		throw null;
	}

	internal static long ToMilliseconds(TimeSpan span)
	{
		throw null;
	}

	static PInvokeUtilities()
	{
		throw null;
	}
}
