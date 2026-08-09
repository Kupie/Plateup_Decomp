using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001D3 RID: 467
	internal class FindNewUnlocks
	{
		// Token: 0x020001D4 RID: 468
		[Obsolete]
		private struct SHasRun : IComponentData
		{
		}

		// Token: 0x020001D5 RID: 469
		[Obsolete("Use FindBonusUnlocks.CRequestReroll instead")]
		public struct CRequestReroll : IComponentData
		{
		}
	}
}
