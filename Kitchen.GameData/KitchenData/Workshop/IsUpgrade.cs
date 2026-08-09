using System;

namespace KitchenData.Workshop
{
	// Token: 0x0200010C RID: 268
	public class IsUpgrade : IWorkshopIndividualCondition, IWorkshopCondition
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x0000BD78 File Offset: 0x00009F78
		public bool Matches(Appliance app)
		{
			return app.IsAnUpgrade;
		}
	}
}
