using System;

namespace Kitchen
{
	// Token: 0x02000122 RID: 290
	public abstract class ItemInteractionSystem : InteractionSystem
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000328 RID: 808 RVA: 0x00002676 File Offset: 0x00000876
		protected override InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Items;
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
