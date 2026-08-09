using System;
using Unity.Collections;

namespace KitchenData
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public struct ScheduleParameters
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x000064F4 File Offset: 0x000046F4
		public override int GetHashCode()
		{
			return (((((((((((((((((((this.Day * 397) ^ this.IsPracticeMode.GetHashCode()) * 397) ^ this.Players) * 397) ^ this.Parameters.GetHashCode()) * 397) ^ this.CustomersPerHour.GetHashCode()) * 397) ^ this.CustomersPerHourIncrease.GetHashCode()) * 397) ^ this.Status.GetHashCode()) * 397) ^ this.TypeValues.GetHashCode()) * 397) ^ this.TypeProbabilities.GetHashCode()) * 397) ^ this.MaxTableSize.GetHashCode()) * 397) ^ this.PrepTime.GetHashCode();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000065CE File Offset: 0x000047CE
		public bool HasStatus(RestaurantStatus status)
		{
			return this.Status.Contains((int)status);
		}

		// Token: 0x040001DD RID: 477
		public bool IsPracticeMode;

		// Token: 0x040001DE RID: 478
		public int Day;

		// Token: 0x040001DF RID: 479
		public int Players;

		// Token: 0x040001E0 RID: 480
		public KitchenParameters Parameters;

		// Token: 0x040001E1 RID: 481
		public float CustomersPerHour;

		// Token: 0x040001E2 RID: 482
		public float CustomersPerHourIncrease;

		// Token: 0x040001E3 RID: 483
		public DataObjectList Status;

		// Token: 0x040001E4 RID: 484
		public FixedListInt128 TypeValues;

		// Token: 0x040001E5 RID: 485
		public FixedListFloat128 TypeProbabilities;

		// Token: 0x040001E6 RID: 486
		public int MaxTableSize;

		// Token: 0x040001E7 RID: 487
		public float PrepTime;
	}
}
