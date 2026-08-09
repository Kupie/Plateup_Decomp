using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000496 RID: 1174
	[UpdateInGroup(typeof(EffectsGroup))]
	[UpdateBefore(typeof(DetermineEffectsGroup))]
	[UpdateBefore(typeof(ApplyEffectsGroup))]
	public class ActivateEffectsGroup : ComponentSystemGroup
	{
		// Token: 0x06000CE8 RID: 3304 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
