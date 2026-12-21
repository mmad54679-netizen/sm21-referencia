using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class AchievementManager
{
	internal class FetchResponse : BaseReferenceHolder
	{
		internal FetchResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		internal NativeAchievement Achievement()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class FetchAllResponse : BaseReferenceHolder, IEnumerable<NativeAchievement>, IEnumerable
	{
		internal FetchAllResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		internal UIntPtr Length()
		{
			throw null;
		}

		private NativeAchievement GetElement(UIntPtr index)
		{
			throw null;
		}

		public IEnumerator<NativeAchievement> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchAllResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private NativeAchievement _003CGetEnumerator_003Eb__4_0(UIntPtr index)
		{
			throw null;
		}
	}

	private readonly GameServices mServices;

	internal AchievementManager(GameServices services)
	{
		throw null;
	}

	internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
	{
		throw null;
	}

	internal void FetchAll(Action<FetchAllResponse> callback)
	{
		throw null;
	}

	private static void InternalFetchAllCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Fetch(string achId, Action<FetchResponse> callback)
	{
		throw null;
	}

	private static void InternalFetchCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Increment(string achievementId, uint numSteps)
	{
		throw null;
	}

	internal void SetStepsAtLeast(string achivementId, uint numSteps)
	{
		throw null;
	}

	internal void Reveal(string achievementId)
	{
		throw null;
	}

	internal void Unlock(string achievementId)
	{
		throw null;
	}
}
