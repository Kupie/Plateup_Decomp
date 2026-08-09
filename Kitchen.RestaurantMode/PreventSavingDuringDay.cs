using System;

namespace Kitchen
{
	// Token: 0x02000098 RID: 152
	public class PreventSavingDuringDay : RestaurantSystem
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00009E34 File Offset: 0x00008034
		protected override void OnUpdate()
		{
			if (base.Has<SIsDayTime>())
			{
				base.Set<SPreventSaving>();
				return;
			}
			base.Clear<SPreventSaving>();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
