using System;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000019 RID: 25
	public class NetworkConnectionMaintainer
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00002BC4 File Offset: 0x00000DC4
		public NetworkConnectionMaintainer(INetworkService service)
		{
			this.Service = service;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00002315 File Offset: 0x00000515
		public bool ShouldTimeout()
		{
			return false;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00002BEC File Offset: 0x00000DEC
		public bool ShouldReconnect()
		{
			if (this.Service.State == PlatformState.Failed)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (realtimeSinceStartup > this.LastConnectionAttempt + this.RetryInterval)
				{
					this.RetryInterval *= 2f;
					this.RetryInterval = Mathf.Min(this.RetryInterval, 30f);
					this.LastConnectionAttempt = realtimeSinceStartup;
					return true;
				}
			}
			if (this.Service.State == PlatformState.Ready)
			{
				this.RetryInterval = this.RetryIntervalBase;
			}
			return false;
		}

		// Token: 0x04000040 RID: 64
		private INetworkService Service;

		// Token: 0x04000041 RID: 65
		private float RetryIntervalBase = 1f;

		// Token: 0x04000042 RID: 66
		private float RetryInterval = 1f;

		// Token: 0x04000043 RID: 67
		private float LastConnectionAttempt;
	}
}
