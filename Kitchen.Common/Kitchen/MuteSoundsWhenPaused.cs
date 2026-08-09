using System;
using Kitchen.Components;

namespace Kitchen
{
	// Token: 0x020001AA RID: 426
	public class MuteSoundsWhenPaused : GenericSystemBase
	{
		// Token: 0x06000585 RID: 1413 RVA: 0x00016B8D File Offset: 0x00014D8D
		protected override void OnUpdate()
		{
			VolumeManagement.SoundIsPaused = base.Time.IsPaused;
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
