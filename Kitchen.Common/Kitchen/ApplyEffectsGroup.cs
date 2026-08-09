using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000498 RID: 1176
	[UpdateAfter(typeof(DetermineEffectsGroup))]
	[UpdateAfter(typeof(ActivateEffectsGroup))]
	[UpdateInGroup(typeof(EffectsGroup))]
	public class ApplyEffectsGroup : ComponentSystemGroup
	{
		// Token: 0x06000CEC RID: 3308 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
