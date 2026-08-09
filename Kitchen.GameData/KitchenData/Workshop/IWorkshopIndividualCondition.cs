using System;

namespace KitchenData.Workshop
{
	// Token: 0x02000107 RID: 263
	public interface IWorkshopIndividualCondition : IWorkshopCondition
	{
		// Token: 0x060002DB RID: 731
		bool Matches(Appliance app);
	}
}
