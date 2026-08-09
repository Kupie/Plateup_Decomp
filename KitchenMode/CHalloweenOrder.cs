using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000380 RID: 896
	public struct CHalloweenOrder : IComponentData
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00028A1E File Offset: 0x00026C1E
		public bool IsTreat
		{
			get
			{
				return !this.IsTrick;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00028A2C File Offset: 0x00026C2C
		public static CHalloweenOrder Trick
		{
			get
			{
				return new CHalloweenOrder
				{
					IsTrick = true,
					State = CHalloweenOrder.Tricks.Random<TrickTreatStates>()
				};
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x00028A5C File Offset: 0x00026C5C
		public static CHalloweenOrder Treat
		{
			get
			{
				return new CHalloweenOrder
				{
					IsTrick = false,
					State = CHalloweenOrder.Treats.Random<TrickTreatStates>()
				};
			}
		}

		// Token: 0x0400097F RID: 2431
		public bool IsTrick;

		// Token: 0x04000980 RID: 2432
		public TrickTreatStates State;

		// Token: 0x04000981 RID: 2433
		private static TrickTreatStates[] Tricks = new TrickTreatStates[]
		{
			TrickTreatStates.TrickStartFire,
			TrickTreatStates.TrickNoPayment,
			TrickTreatStates.TrickExtraMess,
			TrickTreatStates.TrickDoubleOrder,
			TrickTreatStates.TrickExtraRubbish,
			TrickTreatStates.TrickChangeOrders
		};

		// Token: 0x04000982 RID: 2434
		private static TrickTreatStates[] Treats = new TrickTreatStates[]
		{
			TrickTreatStates.TreatDoubleMoney,
			TrickTreatStates.TreatBuffFloors
		};
	}
}
