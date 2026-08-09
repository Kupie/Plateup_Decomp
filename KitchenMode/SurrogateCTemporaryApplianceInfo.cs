using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000592 RID: 1426
	public struct SurrogateCTemporaryApplianceInfo : TypeHash.ISurrogate<CTemporaryApplianceInfo>, TypeHash.ISurrogate, IComponentData
	{
		// Token: 0x06000FF3 RID: 4083 RVA: 0x00043E20 File Offset: 0x00042020
		public IComponentData Convert()
		{
			return new CTemporaryApplianceInfo
			{
				RemainingLifetime = this.RemainingLifetime
			};
		}

		// Token: 0x04000F75 RID: 3957
		public float RemainingLifetime;
	}
}
