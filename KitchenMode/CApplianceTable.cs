using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200005E RID: 94
	public struct CApplianceTable : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00006538 File Offset: 0x00004738
		public bool PreventsSitting(Orientation o)
		{
			switch (o)
			{
			case Orientation.Right:
				return this.PreventSittingRight;
			case Orientation.Down:
				return this.PreventSittingDown;
			case Orientation.Right | Orientation.Down:
				break;
			case Orientation.Left:
				return this.PreventSittingLeft;
			default:
				if (o == Orientation.Up)
				{
					return this.PreventSittingUp;
				}
				break;
			}
			return false;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006575 File Offset: 0x00004775
		public int MaxSeats
		{
			get
			{
				return (this.PreventSittingDown ? 0 : 1) + (this.PreventSittingUp ? 0 : 1) + (this.PreventSittingLeft ? 0 : 1) + (this.PreventSittingRight ? 0 : 1);
			}
		}

		// Token: 0x040000AA RID: 170
		public bool IsIndividualTable;

		// Token: 0x040000AB RID: 171
		public bool IsWaitingTable;

		// Token: 0x040000AC RID: 172
		public bool PreventSittingUp;

		// Token: 0x040000AD RID: 173
		public bool PreventSittingDown;

		// Token: 0x040000AE RID: 174
		public bool PreventSittingLeft;

		// Token: 0x040000AF RID: 175
		public bool PreventSittingRight;

		// Token: 0x040000B0 RID: 176
		public Orientation ActiveChairs;
	}
}
