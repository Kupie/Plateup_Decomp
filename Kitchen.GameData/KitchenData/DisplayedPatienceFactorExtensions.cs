using System;

namespace KitchenData
{
	// Token: 0x02000072 RID: 114
	public static class DisplayedPatienceFactorExtensions
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00006FC2 File Offset: 0x000051C2
		public static bool HasFlagFast(this DisplayedPatienceFactor value, DisplayedPatienceFactor flag)
		{
			return (value & flag) > DisplayedPatienceFactor.None;
		}
	}
}
