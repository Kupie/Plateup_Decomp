using System;
using JetBrains.Annotations;

namespace KitchenData
{
	// Token: 0x020000FC RID: 252
	public struct Factor
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0000B518 File Offset: 0x00009718
		public static float operator *(float value, Factor factor)
		{
			return value * (1f + factor.Value);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000B528 File Offset: 0x00009728
		public static float operator /(float value, Factor factor)
		{
			return value * (1f - factor.Value);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000B538 File Offset: 0x00009738
		public static Factor operator +(Factor f1, Factor f2)
		{
			return f1.Value + f2.Value;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000B54C File Offset: 0x0000974C
		public static Factor operator -(Factor f1, Factor f2)
		{
			return f1.Value - f2.Value;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000B560 File Offset: 0x00009760
		public static bool operator >(Factor f1, Factor f2)
		{
			return f1.Value > f2.Value;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000B570 File Offset: 0x00009770
		public static bool operator <(Factor f1, Factor f2)
		{
			return f1.Value < f2.Value;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000B580 File Offset: 0x00009780
		public float AsMultiplier()
		{
			return 1f + this.Value;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000B58E File Offset: 0x0000978E
		[Pure]
		public Factor Repeat(float mul)
		{
			return this.Value * mul;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000B5A0 File Offset: 0x000097A0
		public static implicit operator Factor(float f)
		{
			return new Factor
			{
				Value = f
			};
		}

		// Token: 0x040004BB RID: 1211
		public float Value;
	}
}
