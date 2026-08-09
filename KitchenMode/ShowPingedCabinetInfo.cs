using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020005AD RID: 1453
	[UpdateBefore(typeof(ShowPingedApplianceInfo))]
	[UpdateBefore(typeof(MakePing))]
	public class ShowPingedCabinetInfo : InteractionSystem
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00045191 File Offset: 0x00043391
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Notify;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x00003F02 File Offset: 0x00002102
		protected override bool AllowAnyMode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00045558 File Offset: 0x00043758
		protected override bool IsPossible(ref InteractionData data)
		{
			Appliance appliance;
			return base.Require<CBlueprintStore>(data.Target, out this.BlueprintStore) && !base.Has<CShowApplianceInfo>(data.Target) && GameData.Main.TryGet<Appliance>(this.BlueprintStore.ApplianceID, out appliance, false) && !(appliance.Name == "");
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x000455BC File Offset: 0x000437BC
		protected override void Perform(ref InteractionData data)
		{
			data.Context.Set<CTemporaryApplianceInfo>(data.Target, new CTemporaryApplianceInfo
			{
				RemainingLifetime = 0.2f,
				Interactor = data.Interactor
			});
			data.Context.Set<CShowApplianceInfo>(data.Target, new CShowApplianceInfo
			{
				Appliance = this.BlueprintStore.ApplianceID,
				ShowPrice = true,
				Price = this.BlueprintStore.Price
			});
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00008438 File Offset: 0x00006638
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000F97 RID: 3991
		private CBlueprintStore BlueprintStore;
	}
}
