// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 223871-224287

public class Socket : IDisposable // TypeDefIndex: 2954
{
	// Fields
	private static object s_InternalSyncObject; // 0x0
	internal static bool s_SupportsIPv4; // 0x8
	internal static bool s_SupportsIPv6; // 0x9
	internal static bool s_OSSupportsIPv6; // 0xA
	internal static bool s_Initialized; // 0xB
	private static bool s_LoggingEnabled; // 0xC
	private bool is_closed; // 0x10
	private bool is_listening; // 0x11
	private bool useOverlappedIO; // 0x12
	private int linger_timeout; // 0x14
	private AddressFamily addressFamily; // 0x18
	private SocketType socketType; // 0x1C
	private ProtocolType protocolType; // 0x20
	internal SafeSocketHandle m_Handle; // 0x28
	internal EndPoint seed_endpoint; // 0x30
	internal SemaphoreSlim ReadSem; // 0x38
	internal SemaphoreSlim WriteSem; // 0x40
	internal bool is_blocking; // 0x48
	internal bool is_bound; // 0x49
	internal bool is_connected; // 0x4A
	private int m_IntCleanedUp; // 0x4C
	internal bool connect_in_progress; // 0x50
	private static AsyncCallback AcceptAsyncCallback; // 0x10
	private static IOAsyncCallback BeginAcceptCallback; // 0x18
	private static IOAsyncCallback BeginAcceptReceiveCallback; // 0x20
	private static AsyncCallback ConnectAsyncCallback; // 0x28
	private static IOAsyncCallback BeginConnectCallback; // 0x30
	private static AsyncCallback DisconnectAsyncCallback; // 0x38
	private static IOAsyncCallback BeginDisconnectCallback; // 0x40
	private static AsyncCallback ReceiveAsyncCallback; // 0x48
	private static IOAsyncCallback BeginReceiveCallback; // 0x50
	private static IOAsyncCallback BeginReceiveGenericCallback; // 0x58
	private static AsyncCallback ReceiveFromAsyncCallback; // 0x60
	private static IOAsyncCallback BeginReceiveFromCallback; // 0x68
	private static AsyncCallback SendAsyncCallback; // 0x70
	private static IOAsyncCallback BeginSendGenericCallback; // 0x78
	private static AsyncCallback SendToAsyncCallback; // 0x80

	// Properties
	[ObsoleteAttribute] // RVA: 0xDA5034 Offset: 0xDA5034 VA: 0xDA5034
	public static bool SupportsIPv4 { get; }
	public static bool OSSupportsIPv4 { get; }
	[ObsoleteAttribute] // RVA: 0xDA506C Offset: 0xDA506C VA: 0xDA506C
	public static bool SupportsIPv6 { get; }
	public static bool OSSupportsIPv6 { get; }
	public IntPtr Handle { get; }
	public AddressFamily AddressFamily { get; }
	public SocketType SocketType { get; }
	public ProtocolType ProtocolType { get; }
	public bool DontFragment { set; }
	public bool DualMode { get; set; }
	private bool IsDualMode { get; }
	private static object InternalSyncObject { get; }
	internal bool CleanedUp { get; }
	public EndPoint LocalEndPoint { get; }
	public bool Blocking { get; set; }
	public bool Connected { get; }
	public bool NoDelay { set; }
	internal static int FamilyHint { get; }

	// Methods

	// RVA: 0x1DEE640 Offset: 0x1DEE640 VA: 0x1DEE640
	public void .ctor(AddressFamily addressFamily, SocketType socketType, ProtocolType protocolType) { }

	// RVA: 0x1DEED2C Offset: 0x1DEED2C VA: 0x1DEED2C
	public static bool get_SupportsIPv4() { }

	// RVA: 0x1DEEDA0 Offset: 0x1DEEDA0 VA: 0x1DEEDA0
	public static bool get_OSSupportsIPv4() { }

	// RVA: 0x1DEEE14 Offset: 0x1DEEE14 VA: 0x1DEEE14
	public static bool get_SupportsIPv6() { }

	// RVA: 0x1DEEE88 Offset: 0x1DEEE88 VA: 0x1DEEE88
	public static bool get_OSSupportsIPv6() { }

	// RVA: 0x1DEEEFC Offset: 0x1DEEEFC VA: 0x1DEEEFC
	public IntPtr get_Handle() { }

	// RVA: 0x1DEEF18 Offset: 0x1DEEF18 VA: 0x1DEEF18
	public AddressFamily get_AddressFamily() { }

	// RVA: 0x1DEEF20 Offset: 0x1DEEF20 VA: 0x1DEEF20
	public SocketType get_SocketType() { }

	// RVA: 0x1DEEF28 Offset: 0x1DEEF28 VA: 0x1DEEF28
	public ProtocolType get_ProtocolType() { }

	// RVA: 0x1DEEF30 Offset: 0x1DEEF30 VA: 0x1DEEF30
	public void set_DontFragment(bool value) { }

	// RVA: 0x1DEF10C Offset: 0x1DEF10C VA: 0x1DEF10C
	public bool get_DualMode() { }

	// RVA: 0x1DEF1F4 Offset: 0x1DEF1F4 VA: 0x1DEF1F4
	public void set_DualMode(bool value) { }

	// RVA: 0x1DEF2B0 Offset: 0x1DEF2B0 VA: 0x1DEF2B0
	private bool get_IsDualMode() { }

	// RVA: 0x1DEF2C8 Offset: 0x1DEF2C8 VA: 0x1DEF2C8
	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags) { }

	// RVA: 0x1DEC7A4 Offset: 0x1DEC7A4 VA: 0x1DEC7A4
	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags) { }

	// RVA: 0x1DEC2E0 Offset: 0x1DEC2E0 VA: 0x1DEC2E0
	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags) { }

	// RVA: 0x1DEFAEC Offset: 0x1DEFAEC VA: 0x1DEFAEC
	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags) { }

	// RVA: 0x1DE7DF4 Offset: 0x1DE7DF4 VA: 0x1DE7DF4
	public int IOControl(IOControlCode ioControlCode, byte[] optionInValue, byte[] optionOutValue) { }

	// RVA: 0x1DEEB0C Offset: 0x1DEEB0C VA: 0x1DEEB0C
	public void SetIPProtectionLevel(IPProtectionLevel level) { }

	// RVA: 0x1DED6D8 Offset: 0x1DED6D8 VA: 0x1DED6D8
	public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state) { }

	// RVA: 0x1DEDAE4 Offset: 0x1DEDAE4 VA: 0x1DEDAE4
	public int EndSend(IAsyncResult asyncResult) { }

	// RVA: 0x1DECE18 Offset: 0x1DECE18 VA: 0x1DECE18
	public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, AsyncCallback callback, object state) { }

	// RVA: 0x1DED224 Offset: 0x1DED224 VA: 0x1DED224
	public int EndReceive(IAsyncResult asyncResult) { }

	// RVA: 0x1DF06E8 Offset: 0x1DF06E8 VA: 0x1DF06E8
	private static object get_InternalSyncObject() { }

	// RVA: 0x1DF07C4 Offset: 0x1DF07C4 VA: 0x1DF07C4
	internal bool get_CleanedUp() { }

	// RVA: 0x1DEE88C Offset: 0x1DEE88C VA: 0x1DEE88C
	internal static void InitializeSockets() { }

	// RVA: 0x1DF0838 Offset: 0x1DF0838 VA: 0x1DF0838 Slot: 4
	public void Dispose() { }

	// RVA: 0x1DF08B4 Offset: 0x1DF08B4 VA: 0x1DF08B4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1DEC8E8 Offset: 0x1DEC8E8 VA: 0x1DEC8E8
	internal void InternalShutdown(SocketShutdown how) { }

	// RVA: 0x1DF0A20 Offset: 0x1DF0A20 VA: 0x1DF0A20
	internal void .ctor(AddressFamily family, SocketType type, ProtocolType proto, SafeSocketHandle safe_handle) { }

	// RVA: 0x1DEEC30 Offset: 0x1DEEC30 VA: 0x1DEEC30
	private void SocketDefaults() { }

	// RVA: 0x1DEEB08 Offset: 0x1DEEB08 VA: 0x1DEEB08
	private IntPtr Socket_internal(AddressFamily family, SocketType type, ProtocolType proto, out int error) { }

	// RVA: 0x1DF0B58 Offset: 0x1DF0B58 VA: 0x1DF0B58
	public EndPoint get_LocalEndPoint() { }

	// RVA: 0x1DF0D00 Offset: 0x1DF0D00 VA: 0x1DF0D00
	private static SocketAddress LocalEndPoint_internal(SafeSocketHandle safeHandle, int family, out int error) { }

	// RVA: 0x1DF0E08 Offset: 0x1DF0E08 VA: 0x1DF0E08
	private static SocketAddress LocalEndPoint_internal(IntPtr socket, int family, out int error) { }

	// RVA: 0x1DF0E0C Offset: 0x1DF0E0C VA: 0x1DF0E0C
	public bool get_Blocking() { }

	// RVA: 0x1DF0E14 Offset: 0x1DF0E14 VA: 0x1DF0E14
	public void set_Blocking(bool value) { }

	// RVA: 0x1DF0EEC Offset: 0x1DF0EEC VA: 0x1DF0EEC
	private static void Blocking_internal(SafeSocketHandle safeHandle, bool block, out int error) { }

	// RVA: 0x1DEE1DC Offset: 0x1DEE1DC VA: 0x1DEE1DC
	internal static void Blocking_internal(IntPtr socket, bool block, out int error) { }

	// RVA: 0x1DF0FE4 Offset: 0x1DF0FE4 VA: 0x1DF0FE4
	public bool get_Connected() { }

	// RVA: 0x1DF0B14 Offset: 0x1DF0B14 VA: 0x1DF0B14
	public void set_NoDelay(bool value) { }

	// RVA: 0x1DF106C Offset: 0x1DF106C VA: 0x1DF106C
	public bool Poll(int microSeconds, SelectMode mode) { }

	// RVA: 0x1DF11E8 Offset: 0x1DF11E8 VA: 0x1DF11E8
	private static bool Poll_internal(SafeSocketHandle safeHandle, SelectMode mode, int timeout, out int error) { }

	// RVA: 0x1DF12F8 Offset: 0x1DF12F8 VA: 0x1DF12F8
	private static bool Poll_internal(IntPtr socket, SelectMode mode, int timeout, out int error) { }

	// RVA: 0x1DF12FC Offset: 0x1DF12FC VA: 0x1DF12FC
	public Socket Accept() { }

	// RVA: 0x1DF1540 Offset: 0x1DF1540 VA: 0x1DF1540
	internal void Accept(Socket acceptSocket) { }

	// RVA: 0x1DF1670 Offset: 0x1DF1670 VA: 0x1DF1670
	public Socket EndAccept(IAsyncResult asyncResult) { }

	// RVA: 0x1DF16A0 Offset: 0x1DF16A0 VA: 0x1DF16A0
	public Socket EndAccept(out byte[] buffer, out int bytesTransferred, IAsyncResult asyncResult) { }

	// RVA: 0x1DF1438 Offset: 0x1DF1438 VA: 0x1DF1438
	private static SafeSocketHandle Accept_internal(SafeSocketHandle safeHandle, out int error, bool blocking) { }

	// RVA: 0x1DF18AC Offset: 0x1DF18AC VA: 0x1DF18AC
	private static IntPtr Accept_internal(IntPtr sock, out int error, bool blocking) { }

	// RVA: 0x1DE8DAC Offset: 0x1DE8DAC VA: 0x1DE8DAC
	public void Bind(EndPoint localEP) { }

	// RVA: 0x1DF1974 Offset: 0x1DF1974 VA: 0x1DF1974
	private static void Bind_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error) { }

	// RVA: 0x1DF1A6C Offset: 0x1DF1A6C VA: 0x1DF1A6C
	private static void Bind_internal(IntPtr sock, SocketAddress sa, out int error) { }

	// RVA: 0x1DF1A70 Offset: 0x1DF1A70 VA: 0x1DF1A70
	public void Listen(int backlog) { }

	// RVA: 0x1DF1B64 Offset: 0x1DF1B64 VA: 0x1DF1B64
	private static void Listen_internal(SafeSocketHandle safeHandle, int backlog, out int error) { }

	// RVA: 0x1DF1C5C Offset: 0x1DF1C5C VA: 0x1DF1C5C
	private static void Listen_internal(IntPtr sock, int backlog, out int error) { }

	// RVA: 0x1DF1C60 Offset: 0x1DF1C60 VA: 0x1DF1C60
	public void Connect(EndPoint remoteEP) { }

	// RVA: 0x1DF20B4 Offset: 0x1DF20B4 VA: 0x1DF20B4
	private static void BeginMConnect(SocketAsyncResult sockares) { }

	// RVA: 0x1DF225C Offset: 0x1DF225C VA: 0x1DF225C
	private static void BeginSConnect(SocketAsyncResult sockares) { }

	// RVA: 0x1DF2628 Offset: 0x1DF2628 VA: 0x1DF2628
	public void EndConnect(IAsyncResult asyncResult) { }

	// RVA: 0x1DF1FBC Offset: 0x1DF1FBC VA: 0x1DF1FBC
	private static void Connect_internal(SafeSocketHandle safeHandle, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x1DF26D4 Offset: 0x1DF26D4 VA: 0x1DF26D4
	private static void Connect_internal(IntPtr sock, SocketAddress sa, out int error, bool blocking) { }

	// RVA: 0x1DF26DC Offset: 0x1DF26DC VA: 0x1DF26DC
	public void Disconnect(bool reuseSocket) { }

	// RVA: 0x1DF28C8 Offset: 0x1DF28C8 VA: 0x1DF28C8
	public void EndDisconnect(IAsyncResult asyncResult) { }

	// RVA: 0x1DF27D0 Offset: 0x1DF27D0 VA: 0x1DF27D0
	private static void Disconnect_internal(SafeSocketHandle safeHandle, bool reuse, out int error) { }

	// RVA: 0x1DF2974 Offset: 0x1DF2974 VA: 0x1DF2974
	private static void Disconnect_internal(IntPtr sock, bool reuse, out int error) { }

	// RVA: 0x1DEF9C8 Offset: 0x1DEF9C8 VA: 0x1DEF9C8
	public int Receive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode) { }

	[CLSCompliantAttribute] // RVA: 0xDA4E9C Offset: 0xDA4E9C VA: 0xDA4E9C
	// RVA: 0x1DEFB98 Offset: 0x1DEFB98 VA: 0x1DEFB98
	public int Receive(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode) { }

	// RVA: 0x1DF049C Offset: 0x1DF049C VA: 0x1DF049C
	public IAsyncResult BeginReceive(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state) { }

	// RVA: 0x1DF0600 Offset: 0x1DF0600 VA: 0x1DF0600
	public int EndReceive(IAsyncResult asyncResult, out SocketError errorCode) { }

	// RVA: 0x1DF2C30 Offset: 0x1DF2C30 VA: 0x1DF2C30
	private static int Receive_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF2E70 Offset: 0x1DF2E70 VA: 0x1DF2E70
	private static int Receive_internal(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF2B24 Offset: 0x1DF2B24 VA: 0x1DF2B24
	private static int Receive_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF2E78 Offset: 0x1DF2E78 VA: 0x1DF2E78
	private static int Receive_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF2E80 Offset: 0x1DF2E80 VA: 0x1DF2E80
	internal int ReceiveFrom(byte[] buffer, int offset, int size, SocketFlags socketFlags, ref EndPoint remoteEP, out SocketError errorCode) { }

	// RVA: 0x1DF3128 Offset: 0x1DF3128 VA: 0x1DF3128
	public int EndReceiveFrom(IAsyncResult asyncResult, ref EndPoint endPoint) { }

	// RVA: 0x1DF3014 Offset: 0x1DF3014 VA: 0x1DF3014
	private static int ReceiveFrom_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking) { }

	// RVA: 0x1DF322C Offset: 0x1DF322C VA: 0x1DF322C
	private static int ReceiveFrom_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, ref SocketAddress sockaddr, out int error, bool blocking) { }

	// RVA: 0x1DEF86C Offset: 0x1DEF86C VA: 0x1DEF86C
	public int Send(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode) { }

	[CLSCompliantAttribute] // RVA: 0xDA4EB0 Offset: 0xDA4EB0 VA: 0xDA4EB0
	// RVA: 0x1DEF374 Offset: 0x1DEF374 VA: 0x1DEF374
	public int Send(IList<ArraySegment<byte>> buffers, SocketFlags socketFlags, out SocketError errorCode) { }

	// RVA: 0x1DF01D8 Offset: 0x1DF01D8 VA: 0x1DF01D8
	public IAsyncResult BeginSend(byte[] buffer, int offset, int size, SocketFlags socketFlags, out SocketError errorCode, AsyncCallback callback, object state) { }

	// RVA: 0x1DF344C Offset: 0x1DF344C VA: 0x1DF344C
	private static void BeginSendCallback(SocketAsyncResult sockares, int sent_so_far) { }

	// RVA: 0x1DF03B4 Offset: 0x1DF03B4 VA: 0x1DF03B4
	public int EndSend(IAsyncResult asyncResult, out SocketError errorCode) { }

	// RVA: 0x1DF3340 Offset: 0x1DF3340 VA: 0x1DF3340
	private static int Send_internal(SafeSocketHandle safeHandle, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF3718 Offset: 0x1DF3718 VA: 0x1DF3718
	private static int Send_internal(IntPtr sock, Socket.WSABUF* bufarray, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF3234 Offset: 0x1DF3234 VA: 0x1DF3234
	private static int Send_internal(SafeSocketHandle safeHandle, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF3720 Offset: 0x1DF3720 VA: 0x1DF3720
	private static int Send_internal(IntPtr sock, byte* buffer, int count, SocketFlags flags, out int error, bool blocking) { }

	// RVA: 0x1DF3728 Offset: 0x1DF3728 VA: 0x1DF3728
	public int EndSendTo(IAsyncResult asyncResult) { }

	// RVA: 0x1DEBACC Offset: 0x1DEBACC VA: 0x1DEBACC
	public object GetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName) { }

	// RVA: 0x1DF37DC Offset: 0x1DF37DC VA: 0x1DF37DC
	private static void GetSocketOption_obj_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error) { }

	// RVA: 0x1DF38EC Offset: 0x1DF38EC VA: 0x1DF38EC
	private static void GetSocketOption_obj_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, out object obj_val, out int error) { }

	// RVA: 0x1DEEFE8 Offset: 0x1DEEFE8 VA: 0x1DEEFE8
	public void SetSocketOption(SocketOptionLevel optionLevel, SocketOptionName optionName, int optionValue) { }

	// RVA: 0x1DF38F0 Offset: 0x1DF38F0 VA: 0x1DF38F0
	private static void SetSocketOption_internal(SafeSocketHandle safeHandle, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error) { }

	// RVA: 0x1DF3A18 Offset: 0x1DF3A18 VA: 0x1DF3A18
	private static void SetSocketOption_internal(IntPtr socket, SocketOptionLevel level, SocketOptionName name, object obj_val, byte[] byte_val, int int_val, out int error) { }

	// RVA: 0x1DF0058 Offset: 0x1DF0058 VA: 0x1DF0058
	public int IOControl(int ioControlCode, byte[] optionInValue, byte[] optionOutValue) { }

	// RVA: 0x1DF3A1C Offset: 0x1DF3A1C VA: 0x1DF3A1C
	private static int IOControl_internal(SafeSocketHandle safeHandle, int ioctl_code, byte[] input, byte[] output, out int error) { }

	// RVA: 0x1DF3B3C Offset: 0x1DF3B3C VA: 0x1DF3B3C
	private static int IOControl_internal(IntPtr sock, int ioctl_code, byte[] input, byte[] output, out int error) { }

	// RVA: 0x1DF3B40 Offset: 0x1DF3B40 VA: 0x1DF3B40
	public void Close() { }

	// RVA: 0x1DEC980 Offset: 0x1DEC980 VA: 0x1DEC980
	public void Close(int timeout) { }

	// RVA: 0x1DEE1EC Offset: 0x1DEE1EC VA: 0x1DEE1EC
	internal static void Close_internal(IntPtr socket, out int error) { }

	// RVA: 0x1DF0928 Offset: 0x1DF0928 VA: 0x1DF0928
	private static void Shutdown_internal(SafeSocketHandle safeHandle, SocketShutdown how, out int error) { }

	// RVA: 0x1DEE1E4 Offset: 0x1DEE1E4 VA: 0x1DEE1E4
	internal static void Shutdown_internal(IntPtr socket, SocketShutdown how, out int error) { }

	// RVA: 0x1DF3B48 Offset: 0x1DF3B48 VA: 0x1DF3B48 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1DF3BB8 Offset: 0x1DF3BB8 VA: 0x1DF3BB8
	private void Linger(IntPtr handle) { }

	// RVA: 0x1DF0C4C Offset: 0x1DF0C4C VA: 0x1DF0C4C
	private void ThrowIfDisposedAndClosed() { }

	// RVA: 0x1DF297C Offset: 0x1DF297C VA: 0x1DF297C
	private void ThrowIfBufferNull(byte[] buffer) { }

	// RVA: 0x1DF29FC Offset: 0x1DF29FC VA: 0x1DF29FC
	private void ThrowIfBufferOutOfRange(byte[] buffer, int offset, int size) { }

	// RVA: 0x1DF0FEC Offset: 0x1DF0FEC VA: 0x1DF0FEC
	private void ThrowIfUdp() { }

	// RVA: 0x1DF1774 Offset: 0x1DF1774 VA: 0x1DF1774
	private SocketAsyncResult ValidateEndIAsyncResult(IAsyncResult ares, string methodName, string argName) { }

	// RVA: 0x1DF2D3C Offset: 0x1DF2D3C VA: 0x1DF2D3C
	private void QueueIOSelectorJob(SemaphoreSlim sem, IntPtr handle, IOSelectorJob job) { }

	// RVA: 0x1DF18B4 Offset: 0x1DF18B4 VA: 0x1DF18B4
	private IPEndPoint RemapIPEndPoint(IPEndPoint input) { }

	// RVA: 0x1DEE1E8 Offset: 0x1DEE1E8 VA: 0x1DEE1E8
	internal static void cancel_blocking_socket_operation(Thread thread) { }

	// RVA: 0x1DF3D34 Offset: 0x1DF3D34 VA: 0x1DF3D34
	internal static int get_FamilyHint() { }

	// RVA: 0x1DF3DD4 Offset: 0x1DF3DD4 VA: 0x1DF3DD4
	private static bool IsProtocolSupported_internal(NetworkInterfaceComponent networkInterface) { }

	// RVA: 0x1DF07D4 Offset: 0x1DF07D4 VA: 0x1DF07D4
	private static bool IsProtocolSupported(NetworkInterfaceComponent networkInterface) { }

	// RVA: 0x1DF3DD8 Offset: 0x1DF3DD8 VA: 0x1DF3DD8
	private static void .cctor() { }
}

// Namespace: 
