using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000101 RID: 257
	public struct SStartDayWarningsSurrogate : TypeHash.ISurrogate<SStartDayWarnings>, TypeHash.ISurrogate, IComponentData
	{
		// Token: 0x06000370 RID: 880 RVA: 0x0000F368 File Offset: 0x0000D568
		public IComponentData Convert()
		{
			return default(SStartDayWarnings);
		}

		// Token: 0x04000250 RID: 592
		public WarningLevel PopupsOpen;

		// Token: 0x04000251 RID: 593
		public WarningLevel SellingRequiredAppliance;

		// Token: 0x04000252 RID: 594
		public WarningLevel TableSize;

		// Token: 0x04000253 RID: 595
		public WarningLevel PlayersNotReady;

		// Token: 0x04000254 RID: 596
		public WarningLevel PostUnopened;

		// Token: 0x04000255 RID: 597
		public WarningLevel MoreThanOneTable;
	}
}
