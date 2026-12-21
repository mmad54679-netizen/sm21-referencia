// namespace: GooglePlayGames.Native.PInvoke
// kind: class
// source: dump.cs lines 561352-561520

internal static class Callbacks // TypeDefIndex: 11201
{
	// Fields
	internal static readonly Action<CommonErrorStatus.UIStatus> NoopUICallback; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	internal static IntPtr ToIntPtr<T>(Action<T> callback, Func<IntPtr, T> conversionFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB81C4 Offset: 0x1FB81C4 VA: 0x1FB81C4
	|-Callbacks.ToIntPtr<AchievementManager.FetchAllResponse>
	|-Callbacks.ToIntPtr<AchievementManager.FetchResponse>
	|-Callbacks.ToIntPtr<EventManager.FetchAllResponse>
	|-Callbacks.ToIntPtr<EventManager.FetchResponse>
	|-Callbacks.ToIntPtr<FetchResponse>
	|-Callbacks.ToIntPtr<FetchScorePageResponse>
	|-Callbacks.ToIntPtr<FetchScoreSummaryResponse>
	|-Callbacks.ToIntPtr<GetCaptureCapabilitiesResponse>
	|-Callbacks.ToIntPtr<GetCaptureStateResponse>
	|-Callbacks.ToIntPtr<IsCaptureAvailableResponse>
	|-Callbacks.ToIntPtr<PlayerManager.FetchListResponse>
	|-Callbacks.ToIntPtr<PlayerManager.FetchResponse>
	|-Callbacks.ToIntPtr<PlayerManager.FetchSelfResponse>
	|-Callbacks.ToIntPtr<PlayerSelectUIResponse>
	|-Callbacks.ToIntPtr<RealtimeManager.FetchInvitationsResponse>
	|-Callbacks.ToIntPtr<RealtimeManager.RealTimeRoomResponse>
	|-Callbacks.ToIntPtr<RealtimeManager.RoomInboxUIResponse>
	|-Callbacks.ToIntPtr<RealtimeManager.WaitingRoomUIResponse>
	|-Callbacks.ToIntPtr<SnapshotManager.CommitResponse>
	|-Callbacks.ToIntPtr<SnapshotManager.FetchAllResponse>
	|-Callbacks.ToIntPtr<SnapshotManager.OpenResponse>
	|-Callbacks.ToIntPtr<SnapshotManager.ReadResponse>
	|-Callbacks.ToIntPtr<SnapshotManager.SnapshotSelectUIResponse>
	|-Callbacks.ToIntPtr<StatsManager.FetchForPlayerResponse>
	|-Callbacks.ToIntPtr<TurnBasedManager.MatchInboxUIResponse>
	|-Callbacks.ToIntPtr<TurnBasedManager.TurnBasedMatchResponse>
	|-Callbacks.ToIntPtr<TurnBasedManager.TurnBasedMatchesResponse>
	|-Callbacks.ToIntPtr<object>
	*/

	// RVA: -1 Offset: -1
	internal static IntPtr ToIntPtr<T, P>(Action<T, P> callback, Func<IntPtr, P> conversionFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1FB7FDC Offset: 0x1FB7FDC VA: 0x1FB7FDC
	|-Callbacks.ToIntPtr<long, NativeConnectionRequest>
	|-Callbacks.ToIntPtr<long, NativeConnectionResponse>
	|-Callbacks.ToIntPtr<long, NativeEndpointDetails>
	|-Callbacks.ToIntPtr<long, NativeStartAdvertisingResult>
	|-Callbacks.ToIntPtr<long, object>
	|
	|-RVA: 0x1FB80D0 Offset: 0x1FB80D0 VA: 0x1FB80D0
	|-Callbacks.ToIntPtr<object, object>
	*/

	// RVA: 0x1DD1F48 Offset: 0x1DD1F48 VA: 0x1DD1F48
	internal static IntPtr ToIntPtr(Delegate callback) { }

	// RVA: -1 Offset: -1
	internal static T IntPtrToTempCallback<T>(IntPtr handle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1758CC4 Offset: 0x1758CC4 VA: 0x1758CC4
	|-Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.MultiplayerStatus>>
	|-Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.ResponseStatus>>
	|-Callbacks.IntPtrToTempCallback<Action<CommonErrorStatus.UIStatus>>
	|-Callbacks.IntPtrToTempCallback<Action<IntPtr>>
	|-Callbacks.IntPtrToTempCallback<object>
	*/

	// RVA: -1 Offset: -1
	private static T IntPtrToCallback<T>(IntPtr handle, bool unpinHandle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1758880 Offset: 0x1758880 VA: 0x1758880
	|-Callbacks.IntPtrToCallback<object>
	*/

	// RVA: -1 Offset: -1
	internal static T IntPtrToPermanentCallback<T>(IntPtr handle) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1758C44 Offset: 0x1758C44 VA: 0x1758C44
	|-Callbacks.IntPtrToPermanentCallback<GameServicesBuilder.AuthFinishedCallback>
	|-Callbacks.IntPtrToPermanentCallback<GameServicesBuilder.AuthStartedCallback>
	|-Callbacks.IntPtrToPermanentCallback<NativeMessageListenerHelper.OnMessageReceived>
	|-Callbacks.IntPtrToPermanentCallback<Action<NearbyConnectionsStatus.InitializationStatus>>
	|-Callbacks.IntPtrToPermanentCallback<Action<Types.VideoCaptureOverlayState>>
	|-Callbacks.IntPtrToPermanentCallback<Action<IntPtr>>
	|-Callbacks.IntPtrToPermanentCallback<Action<NativeRealTimeRoom, MultiplayerParticipant>>
	|-Callbacks.IntPtrToPermanentCallback<Action<long, string>>
	|-Callbacks.IntPtrToPermanentCallback<Action<Types.MultiplayerEvent, string, MultiplayerInvitation>>
	|-Callbacks.IntPtrToPermanentCallback<Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch>>
	|-Callbacks.IntPtrToPermanentCallback<Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool>>
	|-Callbacks.IntPtrToPermanentCallback<object>
	*/

	[MonoPInvokeCallbackAttribute] // RVA: 0xE63310 Offset: 0xE63310 VA: 0xE63310
	// RVA: 0x1DD3548 Offset: 0x1DD3548 VA: 0x1DD3548
	internal static void InternalShowUICallback(CommonErrorStatus.UIStatus status, IntPtr data) { }

	// RVA: 0x1DD20E0 Offset: 0x1DD20E0 VA: 0x1DD20E0
	internal static void PerformInternalCallback(string callbackName, Callbacks.Type callbackType, IntPtr response, IntPtr userData) { }

	// RVA: -1 Offset: -1
	internal static void PerformInternalCallback<T>(string callbackName, Callbacks.Type callbackType, T param1, IntPtr param2, IntPtr userData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x188CA4C Offset: 0x188CA4C VA: 0x188CA4C
	|-Callbacks.PerformInternalCallback<long>
	|
	|-RVA: 0x188CDF0 Offset: 0x188CDF0 VA: 0x188CDF0
	|-Callbacks.PerformInternalCallback<object>
	*/

	// RVA: -1 Offset: -1
	internal static Action<T> AsOnGameThreadCallback<T>(Action<T> toInvokeOnGameThread) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2543D38 Offset: 0x2543D38 VA: 0x2543D38
	|-Callbacks.AsOnGameThreadCallback<AdvertisingResult>
	|
	|-RVA: 0x2543DE0 Offset: 0x2543DE0 VA: 0x2543DE0
	|-Callbacks.AsOnGameThreadCallback<ConnectionRequest>
	|
	|-RVA: 0x2543E88 Offset: 0x2543E88 VA: 0x2543E88
	|-Callbacks.AsOnGameThreadCallback<ConnectionResponse>
	|
	|-RVA: 0x2543F30 Offset: 0x2543F30 VA: 0x2543F30
	|-Callbacks.AsOnGameThreadCallback<bool>
	|
	|-RVA: 0x2543FD8 Offset: 0x2543FD8 VA: 0x2543FD8
	|-Callbacks.AsOnGameThreadCallback<object>
	*/

	// RVA: -1 Offset: -1
	internal static Action<T1, T2> AsOnGameThreadCallback<T1, T2>(Action<T1, T2> toInvokeOnGameThread) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2545060 Offset: 0x2545060 VA: 0x2545060
	|-Callbacks.AsOnGameThreadCallback<Invitation, bool>
	|-Callbacks.AsOnGameThreadCallback<TurnBasedMatch, bool>
	|-Callbacks.AsOnGameThreadCallback<object, bool>
	|
	|-RVA: 0x2544FB8 Offset: 0x2544FB8 VA: 0x2544FB8
	|-Callbacks.AsOnGameThreadCallback<UIStatus, TurnBasedMatch>
	|-Callbacks.AsOnGameThreadCallback<Int32Enum, object>
	|
	|-RVA: 0x2544F10 Offset: 0x2544F10 VA: 0x2544F10
	|-Callbacks.AsOnGameThreadCallback<bool, TurnBasedMatch>
	|-Callbacks.AsOnGameThreadCallback<bool, object>
	|
	|-RVA: 0x2545108 Offset: 0x2545108 VA: 0x2545108
	|-Callbacks.AsOnGameThreadCallback<object, object>
	*/

	// RVA: 0x1DCC3E8 Offset: 0x1DCC3E8 VA: 0x1DCC3E8
	internal static void AsCoroutine(IEnumerator routine) { }

	// RVA: 0x1DD3708 Offset: 0x1DD3708 VA: 0x1DD3708
	internal static byte[] IntPtrAndSizeToByteArray(IntPtr data, UIntPtr dataLength) { }

	// RVA: 0x1DD37E4 Offset: 0x1DD37E4 VA: 0x1DD37E4
	private static void .cctor() { }
}

// Namespace: 
