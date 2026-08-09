using System;

namespace KitchenData
{
	// Token: 0x02000076 RID: 118
	public class Footprint
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00006FCC File Offset: 0x000051CC
		private void CreateData()
		{
			this.Pattern = new ApplianceFootprint[5, 5];
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					if (i == j && i == 2)
					{
						this.Pattern[i, j] = ApplianceFootprint.PlacementTile;
					}
					else
					{
						this.Pattern[i, j] = ApplianceFootprint.Free;
					}
				}
			}
		}

		// Token: 0x04000274 RID: 628
		public ApplianceFootprint[,] Pattern;
	}
}
