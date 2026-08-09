using System;

namespace Kitchen
{
	// Token: 0x02000276 RID: 630
	public static class TransferFlagExtensions
	{
		// Token: 0x0600077F RID: 1919 RVA: 0x0001EFB5 File Offset: 0x0001D1B5
		public static bool Has(this TransferFlags flags, TransferFlags flag)
		{
			return (flags & flag) > TransferFlags.Null;
		}
	}
}
