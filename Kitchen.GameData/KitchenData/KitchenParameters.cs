using System;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x020000E8 RID: 232
	[Serializable]
	public struct KitchenParameters
	{
		// Token: 0x06000266 RID: 614 RVA: 0x0000AAEC File Offset: 0x00008CEC
		public KitchenParameters Add(KitchenParameters other)
		{
			KitchenParameters kitchenParameters = new KitchenParameters
			{
				CustomersPerHour = this.CustomersPerHour + other.CustomersPerHour,
				CustomersPerHourReduction = this.CustomersPerHourReduction + other.CustomersPerHourReduction,
				MinimumGroupSize = this.MinimumGroupSize + other.MinimumGroupSize,
				MaximumGroupSize = this.MaximumGroupSize + other.MaximumGroupSize,
				CurrentCourses = Mathf.Max(this.CurrentCourses, other.CurrentCourses)
			};
			kitchenParameters.MinimumGroupSize = Mathf.Max(1, kitchenParameters.MinimumGroupSize);
			kitchenParameters.MaximumGroupSize = Mathf.Max(kitchenParameters.MaximumGroupSize, kitchenParameters.MinimumGroupSize);
			return kitchenParameters;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000AB98 File Offset: 0x00008D98
		public static KitchenParameters Defaults
		{
			get
			{
				return new KitchenParameters
				{
					CustomersPerHour = 1f,
					CustomersPerHourReduction = 0f,
					MaximumGroupSize = 2,
					MinimumGroupSize = 1,
					CurrentCourses = 1
				};
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000ABE0 File Offset: 0x00008DE0
		public override int GetHashCode()
		{
			return (((((((this.CustomersPerHour.GetHashCode() * 397) ^ this.CustomersPerHourReduction.GetHashCode()) * 397) ^ this.MinimumGroupSize.GetHashCode()) * 397) ^ this.MaximumGroupSize.GetHashCode()) * 397) ^ this.CurrentCourses.GetHashCode();
		}

		// Token: 0x04000448 RID: 1096
		public float CustomersPerHour;

		// Token: 0x04000449 RID: 1097
		public float CustomersPerHourReduction;

		// Token: 0x0400044A RID: 1098
		public int MinimumGroupSize;

		// Token: 0x0400044B RID: 1099
		public int MaximumGroupSize;

		// Token: 0x0400044C RID: 1100
		public int CurrentCourses;
	}
}
