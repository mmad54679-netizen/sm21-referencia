using System;

namespace GooglePlayGames.BasicApi.SavedGame;

public struct SavedGameMetadataUpdate
{
	public struct Builder
	{
		internal bool mDescriptionUpdated;

		internal string mNewDescription;

		internal bool mCoverImageUpdated;

		internal byte[] mNewPngCoverImage;

		internal TimeSpan? mNewPlayedTime;

		public Builder WithUpdatedDescription(string description)
		{
			throw null;
		}

		public Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage)
		{
			throw null;
		}

		public Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime)
		{
			throw null;
		}

		public SavedGameMetadataUpdate Build()
		{
			throw null;
		}
	}

	private readonly bool mDescriptionUpdated;

	private readonly string mNewDescription;

	private readonly bool mCoverImageUpdated;

	private readonly byte[] mNewPngCoverImage;

	private readonly TimeSpan? mNewPlayedTime;

	public bool IsDescriptionUpdated
	{
		get
		{
			throw null;
		}
	}

	public string UpdatedDescription
	{
		get
		{
			throw null;
		}
	}

	public bool IsCoverImageUpdated
	{
		get
		{
			throw null;
		}
	}

	public byte[] UpdatedPngCoverImage
	{
		get
		{
			throw null;
		}
	}

	public bool IsPlayedTimeUpdated
	{
		get
		{
			throw null;
		}
	}

	public TimeSpan? UpdatedPlayedTime
	{
		get
		{
			throw null;
		}
	}

	private SavedGameMetadataUpdate(Builder builder)
	{
		throw null;
	}
}
