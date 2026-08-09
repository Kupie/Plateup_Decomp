using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000003 RID: 3
	public struct CCardPedestal : IComponentData
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020AE File Offset: 0x000002AE
		public bool IsToggleable
		{
			get
			{
				return !this.IsForcedCard && !this.UntoggleableTooManyCards && this.BlockedBy == 0;
			}
		}

		// Token: 0x04000002 RID: 2
		public int CardID;

		// Token: 0x04000003 RID: 3
		public bool IsSelected;

		// Token: 0x04000004 RID: 4
		public int BlockedBy;

		// Token: 0x04000005 RID: 5
		public bool UntoggleableTooManyCards;

		// Token: 0x04000006 RID: 6
		public bool IsForcedCard;
	}
}
