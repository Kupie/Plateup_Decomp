using System;

namespace Kitchen
{
	// Token: 0x020004E1 RID: 1249
	public struct ItemReference
	{
		// Token: 0x06000E70 RID: 3696 RVA: 0x0003E300 File Offset: 0x0003C500
		public static implicit operator int(ItemReference ir)
		{
			return ir.ID;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0003E308 File Offset: 0x0003C508
		public static implicit operator ItemReference(int id)
		{
			return new ItemReference
			{
				ID = id
			};
		}

		// Token: 0x04000C78 RID: 3192
		public int ID;
	}
}
