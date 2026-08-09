using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200024E RID: 590
	[UpdateBefore(typeof(PickUpAndDropAppliance))]
	public class RetrieveBlueprint : ApplianceInteractionSystem
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00003F02 File Offset: 0x00002102
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Grab;
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001A274 File Offset: 0x00018474
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CItemHolder>(data.Interactor, out this.Holder) && base.Require<CBlueprintStore>(data.Target, out this.Store) && !(this.Holder.HeldItem != default(Entity)) && this.Store.InUse;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001A2DC File Offset: 0x000184DC
		protected override void Perform(ref InteractionData data)
		{
			Entity entity = data.Context.CreateEntity();
			data.Context.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = this.Store.BlueprintID
			});
			data.Context.Set<CPosition>(entity, base.GetComponent<CPosition>(data.Interactor));
			data.Context.Set<CApplianceBlueprint>(entity, new CApplianceBlueprint
			{
				Appliance = this.Store.ApplianceID,
				IsCopy = (this.Store.HasBeenCopied || base.Has<CBlueprintStoreOriginalIsCopy>(data.Target))
			});
			if (!Preferences.Get<bool>(Pref.RequirePingForBlueprintInfo))
			{
				data.Context.Set<CShowApplianceInfo>(entity, new CShowApplianceInfo
				{
					Appliance = this.Store.ApplianceID,
					Price = this.Store.Price,
					ShowPrice = true
				});
			}
			data.Context.Set<CForSale>(entity, new CForSale
			{
				Price = this.Store.Price
			});
			data.Context.Set<CShopEntity>(entity, default(CShopEntity));
			data.Context.Add<CHeldAppliance>(entity);
			data.Context.Set<CHeldBy>(entity, new CHeldBy
			{
				Holder = data.Interactor
			});
			data.Context.Set<CItemHolder>(data.Interactor, new CItemHolder
			{
				HeldItem = entity
			});
			if (this.Store.HasBeenCopied)
			{
				this.Store.HasBeenCopied = false;
			}
			else
			{
				this.Store.InUse = false;
				this.Store.ApplianceID = 0;
				this.Store.Price = 0;
				this.Store.BlueprintID = 0;
				base.Unset<CBlueprintStoreOriginalIsCopy>(data.Target);
			}
			this.Store.HasBeenMadeFree = false;
			base.SetComponent<CBlueprintStore>(data.Target, this.Store);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x000164ED File Offset: 0x000146ED
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000579 RID: 1401
		private CItemHolder Holder;

		// Token: 0x0400057A RID: 1402
		private CBlueprintStore Store;
	}
}
