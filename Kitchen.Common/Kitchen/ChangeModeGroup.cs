using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000484 RID: 1156
	[UpdateInGroup(typeof(GameTransitionsCreateGroup), OrderFirst = true)]
	public class ChangeModeGroup : ComponentSystemGroup
	{
		// Token: 0x06000CC0 RID: 3264 RVA: 0x0001EFAD File Offset: 0x0001D1AD
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
