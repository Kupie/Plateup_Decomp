using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000042 RID: 66
	[UpdateBefore(typeof(MakePing))]
	public class ShowPingedCrateInfo : InteractionSystem
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005852 File Offset: 0x00003A52
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Notify;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005855 File Offset: 0x00003A55
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Items;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005858 File Offset: 0x00003A58
		protected override bool IsPossible(ref InteractionData data)
		{
			if (!base.Has<SFranchiseMarker>())
			{
				return false;
			}
			this.ApplianceID = 0;
			CItemHolder citemHolder;
			if (!base.Require<CItemHolder>(data.Target, out citemHolder))
			{
				return false;
			}
			CCrateAppliance ccrateAppliance;
			if (!base.Require<CCrateAppliance>(citemHolder, out ccrateAppliance))
			{
				return false;
			}
			this.Source = citemHolder.HeldItem;
			if (base.Has<ManageApplianceIndicators.CHideApplianceIndicator>(data.Target))
			{
				return false;
			}
			this.ApplianceID = ccrateAppliance.Appliance;
			if (base.Has<CShowApplianceInfo>(data.Target))
			{
				return false;
			}
			Appliance appliance;
			if (!GameData.Main.TryGet<Appliance>(this.ApplianceID, out appliance, false) || appliance.Name == "")
			{
				return false;
			}
			if (!Preferences.Get<bool>(Pref.RequirePingForBlueprintInfo))
			{
				this.Perform(ref data);
				return false;
			}
			return true;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005914 File Offset: 0x00003B14
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Set<CTemporaryApplianceInfo>(this.Source, new CTemporaryApplianceInfo
			{
				RemainingLifetime = 0.2f,
				Interactor = data.Interactor
			});
			CForSale cforSale;
			bool flag = base.Require<CForSale>(data.Target, out cforSale);
			data.Context.Set<CShowApplianceInfo>(this.Source, new CShowApplianceInfo
			{
				Appliance = this.ApplianceID,
				ShowPrice = flag,
				Price = cforSale.Price
			});
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000059A7 File Offset: 0x00003BA7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000A4 RID: 164
		private int ApplianceID;

		// Token: 0x040000A5 RID: 165
		private Entity Source;
	}
}
