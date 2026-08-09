using System;
using UnityEngine;

namespace FlyingWormConsole3
{
	// Token: 0x02000021 RID: 33
	public class ConsoleProRemoteServer : MonoBehaviour
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00005DDC File Offset: 0x00003FDC
		public void Awake()
		{
			Debug.Log("Console Pro Remote Server is disabled in release mode, please use a Development build or define DEBUG to use it");
		}

		// Token: 0x04000115 RID: 277
		public bool useNATPunch;

		// Token: 0x04000116 RID: 278
		public int port = 51000;
	}
}
