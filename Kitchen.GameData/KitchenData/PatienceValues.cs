using System;
using MessagePack;

namespace KitchenData
{
	// Token: 0x02000063 RID: 99
	[Serializable]
	public struct PatienceValues
	{
		// Token: 0x1700001D RID: 29
		public float this[PatienceReason reason]
		{
			get
			{
				float num;
				switch (reason)
				{
				case PatienceReason.Thinking:
					num = this.Thinking;
					break;
				case PatienceReason.Eating:
					num = this.Eating;
					break;
				case PatienceReason.Seating:
					num = this.Seating;
					break;
				case PatienceReason.Service:
					num = this.Service;
					break;
				case PatienceReason.WaitForFood:
					num = this.WaitForFood;
					break;
				case PatienceReason.GetFoodDelivered:
					num = this.GetFoodDelivered;
					break;
				case PatienceReason.Queue:
					num = 0f;
					break;
				default:
					num = 0f;
					break;
				}
				return num;
			}
			set
			{
				switch (reason)
				{
				case PatienceReason.Thinking:
					this.Thinking = value;
					return;
				case PatienceReason.Eating:
					this.Eating = value;
					return;
				case PatienceReason.Seating:
					this.Seating = value;
					return;
				case PatienceReason.Service:
					this.Service = value;
					return;
				case PatienceReason.WaitForFood:
					this.WaitForFood = value;
					return;
				case PatienceReason.GetFoodDelivered:
					this.GetFoodDelivered = value;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006914 File Offset: 0x00004B14
		public PatienceValues ApplyModifiers(PatienceValues m, float offset = 1f)
		{
			return new PatienceValues
			{
				Eating = this.Eating * (offset + m.Eating),
				Thinking = this.Thinking * (offset + m.Thinking),
				Seating = this.Seating * (offset + m.Seating),
				Service = this.Service * (offset + m.Service),
				WaitForFood = this.WaitForFood * (offset + m.WaitForFood),
				GetFoodDelivered = this.GetFoodDelivered * (offset + m.GetFoodDelivered),
				FoodDeliverBonus = this.FoodDeliverBonus + m.FoodDeliverBonus,
				ItemDeliverBonus = this.ItemDeliverBonus + m.ItemDeliverBonus,
				DrinkDeliverBonus = this.DrinkDeliverBonus + m.DrinkDeliverBonus,
				SkipWaitPhase = (this.SkipWaitPhase || m.SkipWaitPhase),
				InfinitePatienceIfQueue = (this.InfinitePatienceIfQueue || m.InfinitePatienceIfQueue),
				DestroyTableIfLeave = (this.DestroyTableIfLeave || m.DestroyTableIfLeave),
				BonusPatienceWhenNearby = (this.BonusPatienceWhenNearby || m.BonusPatienceWhenNearby),
				ResetPatienceOption = (this.ResetPatienceOption || m.ResetPatienceOption),
				ProvidesQueuePatienceBoost = (this.ProvidesQueuePatienceBoost || m.ProvidesQueuePatienceBoost)
			};
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006A7C File Offset: 0x00004C7C
		public static PatienceValues Ones
		{
			get
			{
				return new PatienceValues
				{
					Eating = 1f,
					Thinking = 1f,
					Seating = 1f,
					Service = 1f,
					WaitForFood = 1f,
					GetFoodDelivered = 1f,
					FoodDeliverBonus = 0f,
					ItemDeliverBonus = 0f,
					DrinkDeliverBonus = 0f
				};
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006B00 File Offset: 0x00004D00
		public static PatienceValues Default
		{
			get
			{
				return new PatienceValues
				{
					Eating = 3f,
					Thinking = 3f,
					Seating = 150f,
					Service = 150f,
					WaitForFood = 90f,
					GetFoodDelivered = 15f,
					FoodDeliverBonus = 2f
				};
			}
		}

		// Token: 0x040001F8 RID: 504
		[IgnoreMember]
		private static string _Editor_PatienceMultiplierInfo = "These are applied as Base * (1 + Value), so 0 is neutral, 1 is double and -0.5 is half";

		// Token: 0x040001F9 RID: 505
		[IgnoreMember]
		private static string _Editor_PatienceDeliveryBonuses = "Grant this many extra seconds when this type of item is delivered";

		// Token: 0x040001FA RID: 506
		public float Eating;

		// Token: 0x040001FB RID: 507
		public float Thinking;

		// Token: 0x040001FC RID: 508
		public float Seating;

		// Token: 0x040001FD RID: 509
		public float Service;

		// Token: 0x040001FE RID: 510
		public float WaitForFood;

		// Token: 0x040001FF RID: 511
		public float GetFoodDelivered;

		// Token: 0x04000200 RID: 512
		public float DrinkDeliverBonus;

		// Token: 0x04000201 RID: 513
		public float ItemDeliverBonus;

		// Token: 0x04000202 RID: 514
		public float FoodDeliverBonus;

		// Token: 0x04000203 RID: 515
		public bool SkipWaitPhase;

		// Token: 0x04000204 RID: 516
		public bool InfinitePatienceIfQueue;

		// Token: 0x04000205 RID: 517
		public bool DestroyTableIfLeave;

		// Token: 0x04000206 RID: 518
		public bool BonusPatienceWhenNearby;

		// Token: 0x04000207 RID: 519
		public bool ResetPatienceOption;

		// Token: 0x04000208 RID: 520
		public bool ProvidesQueuePatienceBoost;
	}
}
