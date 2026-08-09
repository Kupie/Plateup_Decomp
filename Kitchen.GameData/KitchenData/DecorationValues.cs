using System;
using MessagePack;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200006C RID: 108
	[MessagePackObject(false)]
	[Serializable]
	public struct DecorationValues
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006C31 File Offset: 0x00004E31
		[IgnoreMember]
		public static DecorationType[] Types
		{
			get
			{
				if (DecorationValues._Types == null)
				{
					Array values = Enum.GetValues(typeof(DecorationType));
					DecorationValues._Types = new DecorationType[values.Length];
					values.CopyTo(DecorationValues._Types, 0);
				}
				return DecorationValues._Types;
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006C6C File Offset: 0x00004E6C
		public DecorationValues ApplyModifiers(DecorationValues d)
		{
			return new DecorationValues
			{
				Exclusive = this.Exclusive + d.Exclusive,
				Affordable = this.Affordable + d.Affordable,
				Charming = this.Charming + d.Charming,
				Formal = this.Formal + d.Formal,
				Kitchen = this.Kitchen + d.Kitchen
			};
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006CE8 File Offset: 0x00004EE8
		public static DecorationBonus Bonus(DecorationType t, int level)
		{
			switch (t)
			{
			case DecorationType.Exclusive:
				switch (level)
				{
				case 1:
					return DecorationBonus.QueuePatienceIncrease;
				case 2:
					return DecorationBonus.MoneyPerDelivery;
				case 3:
					return DecorationBonus.InfinitePatienceIfQueue;
				}
				break;
			case DecorationType.Affordable:
				switch (level)
				{
				case 1:
					return DecorationBonus.WaitTimeDecrease;
				case 2:
					return DecorationBonus.ConsumableReuseChance;
				case 3:
					return DecorationBonus.InformalService;
				}
				break;
			case DecorationType.Exclusive | DecorationType.Affordable:
				break;
			case DecorationType.Charming:
				switch (level)
				{
				case 1:
					return DecorationBonus.IncreasedServicePatience;
				case 2:
					return DecorationBonus.BonusPatienceNearby;
				case 3:
					return DecorationBonus.SeatWithoutClear;
				}
				break;
			default:
				if (t != DecorationType.Formal)
				{
					if (t == DecorationType.Kitchen)
					{
						switch (level)
						{
						case 1:
							return DecorationBonus.DecreasedOrderPatience;
						case 2:
							return DecorationBonus.IncreasedOrderChangeChance;
						case 3:
							return DecorationBonus.IncreasedMess;
						}
					}
				}
				else
				{
					switch (level)
					{
					case 1:
						return DecorationBonus.DecreasedMess;
					case 2:
						return DecorationBonus.IncreasedDeliveryPatience;
					case 3:
						return DecorationBonus.PreventMess;
					}
				}
				break;
			}
			return DecorationBonus.None;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006DB1 File Offset: 0x00004FB1
		public int GetBonusLevel(DecorationType t)
		{
			return Mathf.Clamp(this[t] / 3, 0, 3);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006DC3 File Offset: 0x00004FC3
		public static int GetBonusLevel(int value)
		{
			return Mathf.Clamp(value / 3, 0, 3);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006DCF File Offset: 0x00004FCF
		public int GetPartialLevel(DecorationType t)
		{
			return this[t] % 3;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006DDA File Offset: 0x00004FDA
		public static int GetPartialLevel(int value)
		{
			return value % 3;
		}

		// Token: 0x17000021 RID: 33
		public int this[DecorationType t]
		{
			get
			{
				switch (t)
				{
				case DecorationType.Exclusive:
					return this.Exclusive;
				case DecorationType.Affordable:
					return this.Affordable;
				case DecorationType.Exclusive | DecorationType.Affordable:
					break;
				case DecorationType.Charming:
					return this.Charming;
				default:
					if (t == DecorationType.Formal)
					{
						return this.Formal;
					}
					if (t == DecorationType.Kitchen)
					{
						return this.Kitchen;
					}
					break;
				}
				return 0;
			}
			set
			{
				switch (t)
				{
				case DecorationType.Exclusive:
					this.Exclusive = value;
					return;
				case DecorationType.Affordable:
					this.Affordable = value;
					return;
				case DecorationType.Exclusive | DecorationType.Affordable:
					break;
				case DecorationType.Charming:
					this.Charming = value;
					return;
				default:
					if (t == DecorationType.Formal)
					{
						this.Formal = value;
						return;
					}
					if (t != DecorationType.Kitchen)
					{
						return;
					}
					this.Kitchen = value;
					break;
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00006E8C File Offset: 0x0000508C
		[IgnoreMember]
		public static DecorationValues Neutral
		{
			get
			{
				return default(DecorationValues);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006EA4 File Offset: 0x000050A4
		[IgnoreMember]
		public bool IsNeutral
		{
			get
			{
				return !this.IsChangedFrom(default(DecorationValues));
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006EC4 File Offset: 0x000050C4
		public bool IsChangedFrom(DecorationValues o)
		{
			return this.Exclusive != o.Exclusive || this.Affordable != o.Affordable || this.Charming != o.Charming || this.Formal != o.Formal || this.Kitchen != o.Kitchen;
		}

		// Token: 0x0400023D RID: 573
		[IgnoreMember]
		public const int PointsPerLevel = 3;

		// Token: 0x0400023E RID: 574
		[IgnoreMember]
		public const int MaxLevel = 3;

		// Token: 0x0400023F RID: 575
		[IgnoreMember]
		private static DecorationType[] _Types;

		// Token: 0x04000240 RID: 576
		[Key(0)]
		public int Exclusive;

		// Token: 0x04000241 RID: 577
		[Key(1)]
		public int Affordable;

		// Token: 0x04000242 RID: 578
		[Key(2)]
		public int Charming;

		// Token: 0x04000243 RID: 579
		[Key(3)]
		public int Formal;

		// Token: 0x04000244 RID: 580
		[HideInInspector]
		[Key(4)]
		public int Kitchen;
	}
}
