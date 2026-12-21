using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesUserProfile : IUserProfile
{
	private sealed class _003CLoadImage_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayGamesUserProfile _003C_003E4__this;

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

		public _003CLoadImage_003Ed__19(int _003C_003E1__state)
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

	private string mDisplayName;

	private string mPlayerId;

	private string mAvatarUrl;

	private bool mImageLoading;

	private Texture2D mImage;

	public string userName
	{
		get
		{
			throw null;
		}
	}

	public string id
	{
		get
		{
			throw null;
		}
	}

	public bool isFriend
	{
		get
		{
			throw null;
		}
	}

	public UserState state
	{
		get
		{
			throw null;
		}
	}

	public Texture2D image
	{
		get
		{
			throw null;
		}
	}

	public string AvatarURL
	{
		get
		{
			throw null;
		}
	}

	internal PlayGamesUserProfile(string displayName, string playerId, string avatarUrl)
	{
		throw null;
	}

	protected void ResetIdentity(string displayName, string playerId, string avatarUrl)
	{
		throw null;
	}

	internal IEnumerator LoadImage()
	{
		throw null;
	}

	public override bool Equals(object obj)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
