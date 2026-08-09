using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005AB RID: 1451
	[UpdateBefore(typeof(MakePing))]
	public class ShowPingedApplianceInfo : InteractionSystem
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00045191 File Offset: 0x00043391
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Notify;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00003F02 File Offset: 0x00002102
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Appliances;
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x000452A4 File Offset: 0x000434A4
		protected override bool IsPossible(ref InteractionData data)
		{
			this.ApplianceID = 0;
			CApplianceBlueprint capplianceBlueprint;
			if (base.Require<CApplianceBlueprint>(data.Target, out capplianceBlueprint))
			{
				this.ApplianceID = capplianceBlueprint.Appliance;
			}
			else
			{
				CAppliance cappliance;
				if (!base.Require<CAppliance>(data.Target, out cappliance))
				{
					return false;
				}
				this.ApplianceID = cappliance.ID;
			}
			Appliance appliance;
			return !base.Has<CShowApplianceInfo>(data.Target) && GameData.Main.TryGet<Appliance>(this.ApplianceID, out appliance, false) && !(appliance.Name == "");
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x00045330 File Offset: 0x00043530
		protected override bool ShouldAct(ref InteractionData interaction_data)
		{
			if (!base.Has<CApplianceBlueprint>(interaction_data.Target) || Preferences.Get<bool>(Pref.RequirePingForBlueprintInfo))
			{
				return base.ShouldAct(ref interaction_data);
			}
			if (interaction_data.Attempt.Type != InteractionType.Look)
			{
				return false;
			}
			interaction_data.Attempt.Type = InteractionType.Notify;
			return true;
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x00045370 File Offset: 0x00043570
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Set<CTemporaryApplianceInfo>(data.Target, new CTemporaryApplianceInfo
			{
				RemainingLifetime = 0.2f,
				Interactor = data.Interactor
			});
			CForSale cforSale;
			bool flag = base.Require<CForSale>(data.Target, out cforSale);
			data.Context.Set<CShowApplianceInfo>(data.Target, new CShowApplianceInfo
			{
				Appliance = this.ApplianceID,
				ShowPrice = flag,
				Price = cforSale.Price
			});
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F94 RID: 3988
		private int ApplianceID;
	}
}
