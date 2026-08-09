using System;

namespace KitchenData.Workshop
{
	// Token: 0x0200010D RID: 269
	public class Upgradable : IWorkshopIndividualCondition, IWorkshopCondition
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x0000BD88 File Offset: 0x00009F88
		public bool Matches(Appliance app)
		{
			return app.HasUpgrades;
		}
	}
}
