using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Save : MonoBehaviour
{
	public enum SaveGameState
	{
		StartSave,
		BackedUpFiles,
		CompletedSave,
		DeletedBackups
	}

	public class SaveLog
	{
		public int SaveSlot;

		public SaveGameState SaveState;

		public SaveLog()
		{
			throw null;
		}
	}

	private sealed class _003CLoadData_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int slotNumber;

		public string customerID;

		private string _003CsaveFilename_003E5__2;

		private (float, string)[] _003CloadingInfo_003E5__3;

		private int _003Ci_003E5__4;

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

		public _003CLoadData_003Ed__50(int _003C_003E1__state)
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

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>> _003C_003E9__55_0;

		public static Func<KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>, KeyValuePair<int, SaveMetadata>> _003C_003E9__55_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal KeyValuePair<int, SaveMetadata> _003CGetRecentSave_003Eb__55_0(KeyValuePair<int, SaveMetadata> i, KeyValuePair<int, SaveMetadata> j)
		{
			throw null;
		}

		internal KeyValuePair<int, SaveMetadata> _003CGetRecentSave_003Eb__55_1(KeyValuePair<int, SaveMetadata> i, KeyValuePair<int, SaveMetadata> j)
		{
			throw null;
		}
	}

	public static int saveVersion;

	public static string buildVersion;

	public static string saveUID;

	public static int dataPackID;

	public static int currentSlot;

	private static bool showSaveAnimation;

	private static string saveFileName;

	private static float saveStartTime;

	public static bool saveInProgress;

	private static string errorMethod;

	private static string errorMessage;

	private static string errorStackTrace;

	public static bool LoadGameFailure;

	public static string LoadGameFailureError;

	public static List<int> ChallengeSaveSlots;

	public static void Init()
	{
		throw null;
	}

	public static void SaveData()
	{
		throw null;
	}

	public static void SaveData(int slotNumber, bool showAnimation = true, bool firstSave = false)
	{
		throw null;
	}

	public static bool SaveDataReturnResult(int slotNumber, bool showAnimation = false, bool firstSave = false)
	{
		throw null;
	}

	private static void WriteSaveLog(SaveLog saveLog)
	{
		throw null;
	}

	private static SaveLog GetSaveLog()
	{
		throw null;
	}

	private static void DeleteSaveLog()
	{
		throw null;
	}

	private static void BackupSaveFiles()
	{
		throw null;
	}

	private static void DeleteBackupSaveFiles()
	{
		throw null;
	}

	private static void HandleFailedSave(int slotNumber, SaveGameState saveState)
	{
		throw null;
	}

	public static void ProcessSaveRecovery()
	{
		throw null;
	}

	private static void MakeSaveSnapshot(int slotNumber)
	{
		throw null;
	}

	public static string GenerateUniqueID(int slot, int club)
	{
		throw null;
	}

	private static void SaveGame(int slotNumber, bool showAnimation = true, bool firstSave = false)
	{
		throw null;
	}

	private static bool SaveInBackgroundThread()
	{
		throw null;
	}

	private static void SaveSuccess()
	{
		throw null;
	}

	public static void ReOpenDatabaseConnection()
	{
		throw null;
	}

	public static void GetCouldSaveMetadata()
	{
		throw null;
	}

	private static void CloudMetaDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void GetAndDrawCloudSaveSlotMetadata()
	{
		throw null;
	}

	private static void DrawCloudMetaDataCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void GetFileFromCloud(int cloudSlotNum, int localSlotNum)
	{
		throw null;
	}

	public static Dictionary<int, SaveMetadata> GetSaveGameSlotMetadata()
	{
		throw null;
	}

	public static int GetNumSaveSlots()
	{
		throw null;
	}

	public static bool isSaveSlotsEmpty()
	{
		throw null;
	}

	public static bool HasChallengeSaveSlot()
	{
		throw null;
	}

	public static void DeleteFromCloud(int slotNumber)
	{
		throw null;
	}

	private static void DeleteFromCloudCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void DeleteSaveGame(int slotNumber)
	{
		throw null;
	}

	public static SaveMetadata LoadMetaData(int slotNumber)
	{
		throw null;
	}

	public static Dictionary<int, SaveMetadata> GetSaveGameSlotChallengeMetadata()
	{
		throw null;
	}

	public static SaveMetadata LoadChallengeMetaData(int slotNumber)
	{
		throw null;
	}

	public static string GetSaveUniqueID(int slotNumber)
	{
		throw null;
	}

	public static IEnumerator LoadData(int slotNumber, string customerID)
	{
		throw null;
	}

	public static void fillMissingData(bool loadingInGame)
	{
		throw null;
	}

	public static KeyValuePair<int, SaveMetadata> GetMostRecentSaveFromAllModes()
	{
		throw null;
	}

	public static int GetMostRecentSaveID(Dictionary<int, SaveMetadata> saves = null)
	{
		throw null;
	}

	public static int GetMostRecentChallengeSaveID(Dictionary<int, SaveMetadata> saves = null)
	{
		throw null;
	}

	public static int GetRecentSave()
	{
		throw null;
	}

	public static void SendErrorToDatabase()
	{
		throw null;
	}

	private static void SendErrorCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static int saveVersionCompareTo(string version)
	{
		throw null;
	}

	public Save()
	{
		throw null;
	}

	static Save()
	{
		throw null;
	}
}
