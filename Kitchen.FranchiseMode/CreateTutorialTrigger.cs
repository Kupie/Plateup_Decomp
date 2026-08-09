using System;
using KitchenData;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000008 RID: 8
	public class CreateTutorialTrigger : FranchiseFirstFrameSystem
	{
		// Token: 0x06000014 RID: 20 RVA: 0x0000280A File Offset: 0x00000A0A
		protected override void OnUpdate()
		{
			this.Create(base.Data.Get<Appliance>(AssetReference.TutorialTrigger), new Vector3(5f, 0f, 7f), Vector3.left);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002802 File Offset: 0x00000A02
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
