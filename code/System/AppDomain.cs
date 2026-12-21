// namespace: System
// kind: class
// source: dump.cs lines 54221-54390

public sealed class AppDomain : MarshalByRefObject // TypeDefIndex: 337
{
	// Fields
	private IntPtr _mono_app_domain; // 0x18
	private static string _process_guid; // 0x0
	[ThreadStaticAttribute] // RVA: 0xD95D6C Offset: 0xD95D6C VA: 0xD95D6C
	private static Dictionary<string, object> type_resolve_in_progress; // 0x80000000
	[ThreadStaticAttribute] // RVA: 0xD95D7C Offset: 0xD95D7C VA: 0xD95D7C
	private static Dictionary<string, object> assembly_resolve_in_progress; // 0x80000008
	[ThreadStaticAttribute] // RVA: 0xD95D8C Offset: 0xD95D8C VA: 0xD95D8C
	private static Dictionary<string, object> assembly_resolve_in_progress_refonly; // 0x80000010
	private object _evidence; // 0x20
	private object _granted; // 0x28
	private int _principalPolicy; // 0x30
	[ThreadStaticAttribute] // RVA: 0xD95D9C Offset: 0xD95D9C VA: 0xD95D9C
	private static object _principal; // 0x80000018
	private static AppDomain default_domain; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xD95DAC Offset: 0xD95DAC VA: 0xD95DAC
	private AssemblyLoadEventHandler AssemblyLoad; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xD95DBC Offset: 0xD95DBC VA: 0xD95DBC
	private ResolveEventHandler AssemblyResolve; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xD95DCC Offset: 0xD95DCC VA: 0xD95DCC
	private EventHandler DomainUnload; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xD95DDC Offset: 0xD95DDC VA: 0xD95DDC
	private EventHandler ProcessExit; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xD95DEC Offset: 0xD95DEC VA: 0xD95DEC
	private ResolveEventHandler ResourceResolve; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xD95DFC Offset: 0xD95DFC VA: 0xD95DFC
	private ResolveEventHandler TypeResolve; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xD95E0C Offset: 0xD95E0C VA: 0xD95E0C
	private UnhandledExceptionEventHandler UnhandledException; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xD95E1C Offset: 0xD95E1C VA: 0xD95E1C
	private EventHandler<FirstChanceExceptionEventArgs> FirstChanceException; // 0x70
	private object _domain_manager; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xD95E2C Offset: 0xD95E2C VA: 0xD95E2C
	private ResolveEventHandler ReflectionOnlyAssemblyResolve; // 0x80
	private object _activation; // 0x88
	private object _applicationIdentity; // 0x90
	private List<string> compatibility_switch; // 0x98

	// Properties
	public static AppDomain CurrentDomain { get; }
	[MonoTODOAttribute] // RVA: 0xD9C364 Offset: 0xD9C364 VA: 0xD9C364
	public bool IsHomogenous { get; }
	[MonoTODOAttribute] // RVA: 0xD9C374 Offset: 0xD9C374 VA: 0xD9C374
	public bool IsFullyTrusted { get; }

	// Methods

	// RVA: 0x1FF00E0 Offset: 0x1FF00E0 VA: 0x1FF00E0
	private void .ctor() { }

	// RVA: 0x1FF00E8 Offset: 0x1FF00E8 VA: 0x1FF00E8
	private string getFriendlyName() { }

	// RVA: 0x1FF00EC Offset: 0x1FF00EC VA: 0x1FF00EC
	private static AppDomain getCurDomain() { }

	// RVA: 0x1FF00F0 Offset: 0x1FF00F0 VA: 0x1FF00F0
	public static AppDomain get_CurrentDomain() { }

	// RVA: 0x1FF00F4 Offset: 0x1FF00F4 VA: 0x1FF00F4
	private Assembly[] GetAssemblies(bool refOnly) { }

	// RVA: 0x1FF00FC Offset: 0x1FF00FC VA: 0x1FF00FC Slot: 6
	public Assembly[] GetAssemblies() { }

	// RVA: 0x1FF0104 Offset: 0x1FF0104 VA: 0x1FF0104 Slot: 7
	public object GetData(string name) { }

	// RVA: 0x1FF0108 Offset: 0x1FF0108 VA: 0x1FF0108 Slot: 5
	public override object InitializeLifetimeService() { }

	// RVA: 0x1FF0110 Offset: 0x1FF0110 VA: 0x1FF0110
	internal Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly) { }

	// RVA: 0x1FF0118 Offset: 0x1FF0118 VA: 0x1FF0118 Slot: 8
	public Assembly Load(string assemblyString) { }

	// RVA: 0x1FF0124 Offset: 0x1FF0124 VA: 0x1FF0124
	internal Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly) { }

	// RVA: 0x1FF0250 Offset: 0x1FF0250 VA: 0x1FF0250
	private static AppDomain InternalSetDomainByID(int domain_id) { }

	// RVA: 0x1FF0254 Offset: 0x1FF0254 VA: 0x1FF0254
	private static AppDomain InternalSetDomain(AppDomain context) { }

	// RVA: 0x1FF0258 Offset: 0x1FF0258 VA: 0x1FF0258
	internal static void InternalPushDomainRefByID(int domain_id) { }

	// RVA: 0x1FF025C Offset: 0x1FF025C VA: 0x1FF025C
	internal static void InternalPopDomainRef() { }

	// RVA: 0x1FF0260 Offset: 0x1FF0260 VA: 0x1FF0260
	internal static Context InternalSetContext(Context context) { }

	// RVA: 0x1FF0264 Offset: 0x1FF0264 VA: 0x1FF0264
	internal static Context InternalGetContext() { }

	// RVA: 0x1FF0268 Offset: 0x1FF0268 VA: 0x1FF0268
	internal static Context InternalGetDefaultContext() { }

	// RVA: 0x1FF026C Offset: 0x1FF026C VA: 0x1FF026C
	internal static string InternalGetProcessGuid(string newguid) { }

	// RVA: 0x1FF0270 Offset: 0x1FF0270 VA: 0x1FF0270
	internal static object InvokeInDomainByID(int domain_id, MethodInfo method, object obj, object[] args) { }

	// RVA: 0x1FF03CC Offset: 0x1FF03CC VA: 0x1FF03CC
	internal static string GetProcessGuid() { }

	// RVA: 0x1FF0480 Offset: 0x1FF0480 VA: 0x1FF0480
	private static bool InternalIsFinalizingForUnload(int domain_id) { }

	// RVA: 0x1FF0484 Offset: 0x1FF0484 VA: 0x1FF0484
	public bool IsFinalizingForUnload() { }

	// RVA: 0x1FF049C Offset: 0x1FF049C VA: 0x1FF049C
	private int getDomainID() { }

	// RVA: 0x1FF04A4 Offset: 0x1FF04A4 VA: 0x1FF04A4 Slot: 3
	public override string ToString() { }

	// RVA: 0x1FF04A8 Offset: 0x1FF04A8 VA: 0x1FF04A8
	private void DoAssemblyLoad(Assembly assembly) { }

	// RVA: 0x1FF0998 Offset: 0x1FF0998 VA: 0x1FF0998
	private Assembly DoAssemblyResolve(string name, Assembly requestingAssembly, bool refonly) { }

	// RVA: 0x1FF0C2C Offset: 0x1FF0C2C VA: 0x1FF0C2C
	internal Assembly DoTypeResolve(object name_or_tb) { }

	// RVA: 0x1FF0E98 Offset: 0x1FF0E98 VA: 0x1FF0E98
	internal Assembly DoResourceResolve(string name, Assembly requesting) { }

	// RVA: 0x1FF0FD0 Offset: 0x1FF0FD0 VA: 0x1FF0FD0
	private void DoDomainUnload() { }

	// RVA: 0x1FF0FEC Offset: 0x1FF0FEC VA: 0x1FF0FEC
	internal byte[] GetMarshalledDomainObjRef() { }

	// RVA: 0x1FF10C4 Offset: 0x1FF10C4 VA: 0x1FF10C4
	internal void ProcessMessageInDomain(byte[] arrRequest, CADMethodCallMessage cadMsg, out byte[] arrResponse, out CADMethodReturnMessage cadMrm) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9872C Offset: 0xD9872C VA: 0xD9872C
	// RVA: 0x1FF11EC Offset: 0x1FF11EC VA: 0x1FF11EC Slot: 9
	public void add_DomainUnload(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9873C Offset: 0xD9873C VA: 0xD9873C
	// RVA: 0x1FF1290 Offset: 0x1FF1290 VA: 0x1FF1290 Slot: 10
	public void remove_DomainUnload(EventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9874C Offset: 0xD9874C VA: 0xD9874C
	// RVA: 0x1FF1334 Offset: 0x1FF1334 VA: 0x1FF1334 Slot: 11
	public void add_UnhandledException(UnhandledExceptionEventHandler value) { }

	[CompilerGeneratedAttribute] // RVA: 0xD9875C Offset: 0xD9875C VA: 0xD9875C
	// RVA: 0x1FF13D8 Offset: 0x1FF13D8 VA: 0x1FF13D8 Slot: 12
	public void remove_UnhandledException(UnhandledExceptionEventHandler value) { }

	// RVA: 0x1FF147C Offset: 0x1FF147C VA: 0x1FF147C
	public bool get_IsHomogenous() { }

	// RVA: 0x1FF1484 Offset: 0x1FF1484 VA: 0x1FF1484
	public bool get_IsFullyTrusted() { }
}

// Namespace: System
[FriendAccessAllowedAttribute] // RVA: 0xD8E6BC Offset: 0xD8E6BC VA: 0xD8E6BC
