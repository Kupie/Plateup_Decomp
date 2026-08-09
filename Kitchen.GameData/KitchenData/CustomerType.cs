using System;
using System.Collections.Generic;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200005F RID: 95
	[CreateAssetMenu(fileName = "Customer Type", menuName = "Kitchen/Customer Type")]
	public class CustomerType : GameDataObject
	{
		// Token: 0x060000DC RID: 220 RVA: 0x000063C6 File Offset: 0x000045C6
		protected override void InitialiseDefaults()
		{
			this.PatienceModifiers = PatienceValues.Ones;
			this.OrderingModifiers = OrderingValues.Ones;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000063E0 File Offset: 0x000045E0
		public ValueTuple<int, int> GetGroupSizeBounds(ScheduleParameters schedule_parameters)
		{
			int num = this.MinGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MinimumGroupSize : 0);
			int num2 = this.MaxGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MaximumGroupSize : 0);
			return new ValueTuple<int, int>(num, num2);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00006430 File Offset: 0x00004630
		public float GetExpectedGroupSize(ScheduleParameters schedule_parameters)
		{
			float num = (float)(this.MinGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MinimumGroupSize : 0));
			int num2 = this.MaxGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MaximumGroupSize : 0);
			return (num + (float)num2) / 2f;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00006484 File Offset: 0x00004684
		public int GetGroupSize(ScheduleParameters schedule_parameters)
		{
			int num = this.MinGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MinimumGroupSize : 0);
			int num2 = this.MaxGroupSize + (this.RelativeGroupSize ? schedule_parameters.Parameters.MaximumGroupSize : 0);
			return global::UnityEngine.Random.Range(num, num2 + 1);
		}

		// Token: 0x040001D5 RID: 469
		public bool IsGenericGroup;

		// Token: 0x040001D6 RID: 470
		public bool RelativeGroupSize;

		// Token: 0x040001D7 RID: 471
		public int MinGroupSize;

		// Token: 0x040001D8 RID: 472
		public int MaxGroupSize;

		// Token: 0x040001D9 RID: 473
		public PatienceValues PatienceModifiers;

		// Token: 0x040001DA RID: 474
		public OrderingValues OrderingModifiers;

		// Token: 0x040001DB RID: 475
		public List<PlayerCosmetic> Cosmetics = new List<PlayerCosmetic>();

		// Token: 0x040001DC RID: 476
		public List<ICustomerProperty> Properties = new List<ICustomerProperty>();
	}
}
