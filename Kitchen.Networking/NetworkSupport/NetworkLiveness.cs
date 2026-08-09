using System;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000021 RID: 33
	public class NetworkLiveness : ILiveness
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002CAB File Offset: 0x00000EAB
		public virtual bool IsLive
		{
			get
			{
				return Time.realtimeSinceStartup - this.LastLiveness < this.MaxLivenessTimeout;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00002CC1 File Offset: 0x00000EC1
		public virtual bool IsGoodQuality
		{
			get
			{
				return Time.realtimeSinceStartup - this.LastLiveness < this.MaxLivenessWarning;
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00002CD7 File Offset: 0x00000ED7
		public void RefreshLiveness()
		{
			this.LastLiveness = Time.realtimeSinceStartup;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002CE4 File Offset: 0x00000EE4
		public NetworkLiveness()
		{
			this.RefreshLiveness();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00002D08 File Offset: 0x00000F08
		public void SetUnlive()
		{
			this.LastLiveness = -1f;
		}

		// Token: 0x04000060 RID: 96
		public float MaxLivenessTimeout = 15f;

		// Token: 0x04000061 RID: 97
		public float MaxLivenessWarning = 2f;

		// Token: 0x04000062 RID: 98
		private float LastLiveness;
	}
}
