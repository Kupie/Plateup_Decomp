using System;
using KitchenData;

namespace Kitchen
{
	// Token: 0x020000D8 RID: 216
	public class EnableStatusByMapType : RestaurantSystem
	{
		// Token: 0x060002DD RID: 733 RVA: 0x0000CE2C File Offset: 0x0000B02C
		protected override void OnUpdate()
		{
			if (!base.Has<SLayout>())
			{
				return;
			}
			CSetting csetting;
			if (!base.Require<CSetting>(base.GetEntity<SLayout>(), out csetting))
			{
				return;
			}
			if (csetting.RestaurantSetting == AssetReference.JanuarySetting)
			{
				base.SetStatus(RestaurantStatus.JanuaryRedEnvelopes, true);
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
