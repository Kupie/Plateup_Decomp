using System;
using UnityEngine;

// Token: 0x02000002 RID: 2
public static class ConsoleProDebug
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public static void Clear()
	{
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00002052 File Offset: 0x00000252
	public static void LogToFilter(string inLog, string inFilterName, global::UnityEngine.Object inContext = null)
	{
		Debug.Log(inLog + "\nCPAPI:{\"cmd\":\"Filter\", \"name\":\"" + inFilterName + "\"}", inContext);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x0000206B File Offset: 0x0000026B
	public static void LogAsType(string inLog, string inTypeName, global::UnityEngine.Object inContext = null)
	{
		Debug.Log(inLog + "\nCPAPI:{\"cmd\":\"LogType\", \"name\":\"" + inTypeName + "\"}", inContext);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002084 File Offset: 0x00000284
	public static void Watch(string inName, string inValue)
	{
		Debug.Log(string.Concat(new string[] { inName, " : ", inValue, "\nCPAPI:{\"cmd\":\"Watch\", \"name\":\"", inName, "\"}" }));
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000020BA File Offset: 0x000002BA
	public static void Search(string inText)
	{
		Debug.Log("\nCPAPI:{\"cmd\":\"Search\", \"text\":\"" + inText + "\"}");
	}
}
