using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen.ShopBuilder
{
	// Token: 0x020006E1 RID: 1761
	public struct CShopBuilderOption : IComponentData
	{
		// Token: 0x060013BF RID: 5055 RVA: 0x00054D60 File Offset: 0x00052F60
		public CShopBuilderOption(Appliance appliance)
		{
			this = default(CShopBuilderOption);
			this.Appliance = appliance.ID;
			this.Tags = appliance.ShoppingTags;
			this.DecorationRequired = appliance.ThemeRequired;
			this.BasePrice = appliance.PurchaseCost;
			this.SellAsUpgrade = appliance.IsPurchasableAsUpgrade;
			this.Filter = appliance.ShopRequirementFilter;
			this.StapleWhenMissing = appliance.StapleWhenMissing;
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00054DC8 File Offset: 0x00052FC8
		public bool IsSuitableForDesk()
		{
			return !this.IsRemoved && !this.SellAsUpgrade && (this.Tags & ShoppingTags.Decoration) == ShoppingTags.None && (this.Tags & ShoppingTags.SpecialEvent) == ShoppingTags.None && this.DecorationRequired == DecorationType.Null;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x00054E05 File Offset: 0x00053005
		public bool TakesStapleSlot
		{
			get
			{
				return !this.IsRemoved && this.Staple > ShopStapleType.NonStaple;
			}
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00054E1A File Offset: 0x0005301A
		public bool MatchesRequestTags(ShoppingTags tags)
		{
			if ((tags & ShoppingTags.Basic) != ShoppingTags.None)
			{
				return this.Staple > ShopStapleType.NonStaple;
			}
			return (tags & this.Tags) != ShoppingTags.None && this.Staple == ShopStapleType.NonStaple;
		}

		// Token: 0x0400139A RID: 5018
		public readonly int Appliance;

		// Token: 0x0400139B RID: 5019
		public readonly ShoppingTags Tags;

		// Token: 0x0400139C RID: 5020
		public readonly int BasePrice;

		// Token: 0x0400139D RID: 5021
		public readonly DecorationType DecorationRequired;

		// Token: 0x0400139E RID: 5022
		public readonly bool SellAsUpgrade;

		// Token: 0x0400139F RID: 5023
		public readonly ShopRequirementFilter Filter;

		// Token: 0x040013A0 RID: 5024
		public readonly bool StapleWhenMissing;

		// Token: 0x040013A1 RID: 5025
		public bool IsRemoved;

		// Token: 0x040013A2 RID: 5026
		public ShopStapleType Staple;

		// Token: 0x040013A3 RID: 5027
		public SystemReference FilteredBy;
	}
}
