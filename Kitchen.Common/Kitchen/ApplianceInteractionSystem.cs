using System;

namespace Kitchen
{
	// Token: 0x02000123 RID: 291
	public abstract class ApplianceInteractionSystem : InteractionSystem
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600032B RID: 811 RVA: 0x000031ED File Offset: 0x000013ED
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Appliances;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
