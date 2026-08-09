using System;

namespace Kitchen
{
	// Token: 0x0200024F RID: 591
	public class StoreBlueprint : ApplianceInteractionSystem
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00003F02 File Offset: 0x00002102
		protected override InteractionType RequiredType
		{
			get
			{
				return InteractionType.Grab;
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001A4D0 File Offset: 0x000186D0
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CItemHolder>(data.Interactor, out this.Holder) && base.Require<CApplianceBlueprint>(this.Holder, out this.Blueprint) && base.Require<CForSale>(this.Holder, out this.Sale) && base.Require<CAppliance>(this.Holder, out this.Appliance) && base.Require<CBlueprintStore>(data.Target, out this.Store) && this.DeterminePossible();
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001A560 File Offset: 0x00018760
		private bool DeterminePossible()
		{
			if (this.Blueprint.IsCopy)
			{
				if (this.Store.InUse)
				{
					if (this.Store.ApplianceID != this.Blueprint.Appliance)
					{
						return false;
					}
					if (this.Store.Price != this.Sale.Price)
					{
						return false;
					}
					if (this.Store.BlueprintID != this.Appliance.ID)
					{
						return false;
					}
				}
			}
			else if (this.Store.InUse)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0001A5E8 File Offset: 0x000187E8
		protected override void Perform(ref InteractionData data)
		{
			if (this.Blueprint.IsCopy)
			{
				if (this.Store.InUse)
				{
					this.Store.HasBeenCopied = true;
				}
				else
				{
					base.Set<CBlueprintStoreOriginalIsCopy>(data.Target);
				}
			}
			else
			{
				this.Store.HasBeenCopied = false;
			}
			data.Context.Destroy(this.Holder.HeldItem);
			data.Context.Set<CItemHolder>(data.Interactor, default(CItemHolder));
			this.Store.InUse = true;
			this.Store.Price = this.Sale.Price;
			this.Store.ApplianceID = this.Blueprint.Appliance;
			this.Store.BlueprintID = this.Appliance.ID;
			this.Store.HasBeenMadeFree = false;
			base.SetComponent<CBlueprintStore>(data.Target, this.Store);
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x000164ED File Offset: 0x000146ED
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400057B RID: 1403
		private CItemHolder Holder;

		// Token: 0x0400057C RID: 1404
		private CApplianceBlueprint Blueprint;

		// Token: 0x0400057D RID: 1405
		private CForSale Sale;

		// Token: 0x0400057E RID: 1406
		private CAppliance Appliance;

		// Token: 0x0400057F RID: 1407
		private CBlueprintStore Store;
	}
}
