using System;

namespace KitchenData
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public struct OrderingValues
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x000065DC File Offset: 0x000047DC
		public OrderingValues ApplyModifiers(OrderingValues m, float offset = 1f)
		{
			return new OrderingValues
			{
				StarterModifier = this.StarterModifier * (offset + m.StarterModifier),
				DessertModifier = this.DessertModifier * (offset + m.DessertModifier),
				SidesModifier = this.SidesModifier * (offset + m.SidesModifier),
				ChangeMindModifier = this.ChangeMindModifier + m.ChangeMindModifier,
				RepeatCourseModifier = this.RepeatCourseModifier + m.RepeatCourseModifier,
				GroupOrdersSame = (this.GroupOrdersSame || m.GroupOrdersSame),
				SidesOptional = (this.SidesOptional || m.SidesOptional),
				IsOnlyFlatFee = (this.IsOnlyFlatFee || m.IsOnlyFlatFee),
				MessFactor = this.MessFactor * (offset + m.MessFactor),
				PreventMess = (this.PreventMess || m.PreventMess),
				SeatWithoutClear = (this.SeatWithoutClear || m.SeatWithoutClear),
				FlatFee = this.FlatFee + m.FlatFee,
				MinimumShare = this.MinimumShare + m.MinimumShare,
				BonusPerDelivery = this.BonusPerDelivery + m.BonusPerDelivery,
				PriceModifier = this.PriceModifier + m.PriceModifier,
				ConsumableReuseChance = this.ConsumableReuseChance + (1f - this.ConsumableReuseChance) * m.ConsumableReuseChance
			};
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000675C File Offset: 0x0000495C
		public static OrderingValues Ones
		{
			get
			{
				return new OrderingValues
				{
					StarterModifier = 1f,
					DessertModifier = 1f,
					SidesModifier = 1f,
					ChangeMindModifier = 0f,
					RepeatCourseModifier = 0f,
					GroupOrdersSame = false,
					SidesOptional = false,
					IsOnlyFlatFee = false,
					FlatFee = 0,
					BonusPerDelivery = 0,
					PreventMess = false,
					MessFactor = 1f,
					PriceModifier = 0f
				};
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000067F8 File Offset: 0x000049F8
		public static OrderingValues Default
		{
			get
			{
				return new OrderingValues
				{
					StarterModifier = 0.25f,
					DessertModifier = 0.25f,
					SidesModifier = 0.25f,
					MessFactor = 1f
				};
			}
		}

		// Token: 0x040001E8 RID: 488
		public float StarterModifier;

		// Token: 0x040001E9 RID: 489
		public float DessertModifier;

		// Token: 0x040001EA RID: 490
		public float SidesModifier;

		// Token: 0x040001EB RID: 491
		public float ChangeMindModifier;

		// Token: 0x040001EC RID: 492
		public float RepeatCourseModifier;

		// Token: 0x040001ED RID: 493
		public bool GroupOrdersSame;

		// Token: 0x040001EE RID: 494
		public bool SidesOptional;

		// Token: 0x040001EF RID: 495
		public bool IsOnlyFlatFee;

		// Token: 0x040001F0 RID: 496
		public int BonusPerDelivery;

		// Token: 0x040001F1 RID: 497
		public float ConsumableReuseChance;

		// Token: 0x040001F2 RID: 498
		public float MessFactor;

		// Token: 0x040001F3 RID: 499
		public bool PreventMess;

		// Token: 0x040001F4 RID: 500
		public int MinimumShare;

		// Token: 0x040001F5 RID: 501
		public float PriceModifier;

		// Token: 0x040001F6 RID: 502
		public int FlatFee;

		// Token: 0x040001F7 RID: 503
		public bool SeatWithoutClear;
	}
}
