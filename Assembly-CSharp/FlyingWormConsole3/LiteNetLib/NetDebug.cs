using System;
using System.Diagnostics;
using UnityEngine;

namespace FlyingWormConsole3.LiteNetLib
{
	// Token: 0x02000036 RID: 54
	public static class NetDebug
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00006B54 File Offset: 0x00004D54
		private static void WriteLogic(NetLogLevel logLevel, string str, params object[] args)
		{
			object debugLogLock = NetDebug.DebugLogLock;
			lock (debugLogLock)
			{
				if (NetDebug.Logger == null)
				{
					global::UnityEngine.Debug.Log(string.Format(str, args));
				}
				else
				{
					NetDebug.Logger.WriteNet(logLevel, str, args);
				}
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00006BB0 File Offset: 0x00004DB0
		[Conditional("DEBUG_MESSAGES")]
		internal static void Write(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Trace, str, args);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006BBA File Offset: 0x00004DBA
		[Conditional("DEBUG_MESSAGES")]
		internal static void Write(NetLogLevel level, string str, params object[] args)
		{
			NetDebug.WriteLogic(level, str, args);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00006BC4 File Offset: 0x00004DC4
		[Conditional("DEBUG_MESSAGES")]
		[Conditional("DEBUG")]
		internal static void WriteForce(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Trace, str, args);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00006BCE File Offset: 0x00004DCE
		[Conditional("DEBUG_MESSAGES")]
		[Conditional("DEBUG")]
		internal static void WriteForce(NetLogLevel level, string str, params object[] args)
		{
			NetDebug.WriteLogic(level, str, args);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00006BD8 File Offset: 0x00004DD8
		internal static void WriteError(string str, params object[] args)
		{
			NetDebug.WriteLogic(NetLogLevel.Error, str, args);
		}

		// Token: 0x04000168 RID: 360
		public static INetLogger Logger = null;

		// Token: 0x04000169 RID: 361
		private static readonly object DebugLogLock = new object();
	}
}
