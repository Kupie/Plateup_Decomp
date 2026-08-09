using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200000B RID: 11
	public class CreateTestResearch : ResearchFirstFrameSystem
	{
		// Token: 0x0600001C RID: 28 RVA: 0x00002840 File Offset: 0x00000A40
		protected override void OnUpdate()
		{
			base.Create(AssetReference.ResearchAppliance, new Vector3(0f, 0f, 3f), Vector3.back);
			base.Create(base.Data.Get<Item>(AssetReference.ResearchFlask), new Vector3(2f, 0f, 0f), Vector3.back);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002182 File Offset: 0x00000382
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
