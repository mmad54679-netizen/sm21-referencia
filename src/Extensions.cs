using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UI;

public static class Extensions
{
	private sealed class _003CSliceRow_003Ed__15<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private T _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private T[,] array;

		public T[,] _003C_003E3__array;

		private int row;

		public int _003C_003E3__row;

		private int _003Ci_003E5__2;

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

		public _003CSliceRow_003Ed__15(int _003C_003E1__state)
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

	private static GregorianCalendar _gc;

	private static Random rng;

	public static byte GetWeekOfMonth(DateTime time)
	{
		throw null;
	}

	private static byte GetWeekOfYear(DateTime time)
	{
		throw null;
	}

	public static int GetEpochSeconds(DateTime date)
	{
		throw null;
	}

	public static long GetEpochSecondsLong(DateTime date)
	{
		throw null;
	}

	public static DateTime FromEpochSeconds(DateTime date, long EpochSeconds)
	{
		throw null;
	}

	public static DateTime Round(DateTime date, TimeSpan span)
	{
		throw null;
	}

	public static DateTime Floor(DateTime date, TimeSpan span)
	{
		throw null;
	}

	public static DateTime Ceil(DateTime date, TimeSpan span)
	{
		throw null;
	}

	public static T SelectRandomElement<T>(List<T> list)
	{
		throw null;
	}

	public static void Shuffle<T>(IList<T> list)
	{
		throw null;
	}

	public static void SeededShuffle<T>(IList<T> list)
	{
		throw null;
	}

	public static IEnumerable<T> Slice<T>(IEnumerable<T> collection, int start, int count)
	{
		throw null;
	}

	public static List<T> Splice<T>(List<T> source, int index, int count)
	{
		throw null;
	}

	public static IEnumerable<T> SliceRow<T>(T[,] array, int row)
	{
		throw null;
	}

	public static T Pop<T>(List<T> list)
	{
		throw null;
	}

	public static T Clamp<T>(T value, T min, T max) where T : IComparable<T>
	{
		throw null;
	}

	public static string FirstLetterToUpperCaseOrConvertNullToEmptyString(string s)
	{
		throw null;
	}

	public static char CheckForEmoji(char c)
	{
		throw null;
	}

	public static void ScrollToTop(ScrollRect scrollRect)
	{
		throw null;
	}

	public static void ScrollToBottom(ScrollRect scrollRect)
	{
		throw null;
	}

	static Extensions()
	{
		throw null;
	}
}
