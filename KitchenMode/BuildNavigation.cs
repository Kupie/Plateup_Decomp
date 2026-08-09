using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020006B5 RID: 1717
	[FilterModes(AllowedModes = GameSetupMode.All)]
	public class BuildNavigation : GameSystemBase
	{
		// Token: 0x06001356 RID: 4950 RVA: 0x00053379 File Offset: 0x00051579
		protected override void Initialise()
		{
			base.Initialise();
			this.RebuildNavigation();
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00053387 File Offset: 0x00051587
		protected override void OnUpdate()
		{
			if (global::UnityEngine.Random.value < 0.0001f)
			{
				this.RebuildNavigation();
			}
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x0000224F File Offset: 0x0000044F
		public void RebuildNavigation()
		{
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
