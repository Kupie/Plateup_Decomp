using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000497 RID: 1175
	[UpdateInGroup(typeof(EffectsGroup))]
	[UpdateAfter(typeof(ActivateEffectsGroup))]
	[UpdateBefore(typeof(ApplyEffectsGroup))]
	public class DetermineEffectsGroup : ComponentSystemGroup
	{
		// Token: 0x06000CEA RID: 3306 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
