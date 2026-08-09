using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005AC RID: 1452
	[UpdateBefore(typeof(ShowPingedApplianceInfo))]
	[UpdateBefore(typeof(MakePing))]
	public class ShowPingedBlueprintDeskInfo : InteractionSystem
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00045191 File Offset: 0x00043391
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Notify;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool AllowAnyMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x000453FC File Offset: 0x000435FC
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Require<CGrantsExtraBlueprint>(data.Target, out this.GrantsBlueprint))
			{
				return false;
			}
			if (!GameData.Main.TryGet<Appliance>(this.GrantsBlueprint.ID, out this.CachedApplianceInfo, false) || this.CachedApplianceInfo.Name == "")
			{
				return false;
			}
			CShowApplianceInfo cshowApplianceInfo;
			if (base.Require<CShowApplianceInfo>(data.Target, out cshowApplianceInfo))
			{
				if (base.Has<CTemporaryApplianceInfo>(data.Target) && cshowApplianceInfo.Appliance != this.GrantsBlueprint.ID)
				{
					data.Context.Set<CShowApplianceInfo>(data.Target, new CShowApplianceInfo
					{
						Appliance = this.GrantsBlueprint.ID,
						ShowPrice = true,
						Price = this.CachedApplianceInfo.PurchaseCost
					});
				}
				return false;
			}
			return true;
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x000454D0 File Offset: 0x000436D0
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Set<CTemporaryApplianceInfo>(data.Target, new CTemporaryApplianceInfo
			{
				RemainingLifetime = 0.2f,
				Interactor = data.Interactor
			});
			data.Context.Set<CShowApplianceInfo>(data.Target, new CShowApplianceInfo
			{
				Appliance = this.GrantsBlueprint.ID,
				ShowPrice = true,
				Price = this.CachedApplianceInfo.PurchaseCost
			});
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F95 RID: 3989
		private CGrantsExtraBlueprint GrantsBlueprint;

		// Token: 0x04000F96 RID: 3990
		private Appliance CachedApplianceInfo;
	}
}
