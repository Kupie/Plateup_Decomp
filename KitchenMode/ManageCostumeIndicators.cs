using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005A3 RID: 1443
	public class ManageCostumeIndicators : PlayerSpecificUIIndicator<CCosmeticSelector, CCostumeChangeInfo>
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x00044D0D File Offset: 0x00042F0D
		protected override ViewType ViewType
		{
			get
			{
				return ViewType.CostumeChangeInfo;
			}
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00044D14 File Offset: 0x00042F14
		protected override CCostumeChangeInfo GetInfo(Entity source, CCosmeticSelector selector, CTriggerPlayerSpecificUI trigger, CPlayer player)
		{
			return new CCostumeChangeInfo
			{
				CurrentCostume = 1,
				Player = player,
				PlayerEntity = trigger.TriggerEntity
			};
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x00044D55 File Offset: 0x00042F55
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
