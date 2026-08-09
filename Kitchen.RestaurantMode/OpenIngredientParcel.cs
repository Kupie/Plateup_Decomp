using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001AA RID: 426
	public class OpenIngredientParcel : ApplianceInteractionSystem
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001A769 File Offset: 0x00018969
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CLetterIngredient>(data.Target, out this.Letter) && base.Require<CPosition>(data.Target, out this.Position);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001A798 File Offset: 0x00018998
		protected override void Perform(ref InteractionData data)
		{
			bool flag = base.GetOrDefault<SGlobalStatusList>().Has(RestaurantStatus.HeatWeakStartingAppliances);
			data.Context.Destroy(data.Target);
			int num = base.Data.ReferableObjects.DefaultProvider.ID;
			Item item;
			if (base.Data.TryGet<Item>(this.Letter.IngredientID, out item, true))
			{
				Appliance appliance = item.DedicatedProvider;
				if (flag && appliance != null && appliance.WeakVariant != null)
				{
					appliance = appliance.WeakVariant;
				}
				num = ((appliance == null) ? base.Data.ReferableObjects.DefaultProvider.ID : appliance.ID);
			}
			Entity entity = data.Context.CreateEntity();
			data.Context.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = num
			});
			data.Context.Set<CItemProvider>(entity, CItemProvider.InfiniteItemProvider(this.Letter.IngredientID));
			data.Context.Set<CPosition>(entity, new CPosition(this.Position));
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400042C RID: 1068
		private CLetterIngredient Letter;

		// Token: 0x0400042D RID: 1069
		private CPosition Position;
	}
}
