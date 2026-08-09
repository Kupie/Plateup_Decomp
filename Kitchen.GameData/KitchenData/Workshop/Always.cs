using System;

namespace KitchenData.Workshop
{
	// Token: 0x0200010A RID: 266
	public class Always : IWorkshopIndividualCondition, IWorkshopCondition
	{
		// Token: 0x060002DF RID: 735 RVA: 0x0000BD4C File Offset: 0x00009F4C
		public bool Matches(Appliance app)
		{
			return true;
		}
	}
}
