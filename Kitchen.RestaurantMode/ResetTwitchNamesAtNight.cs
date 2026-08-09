using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000091 RID: 145
	public class ResetTwitchNamesAtNight : StartOfNightSystem
	{
		// Token: 0x060001DC RID: 476 RVA: 0x000099A0 File Offset: 0x00007BA0
		protected override void OnUpdate()
		{
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(TwitchNameList.CReshuffleNameList) });
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00006739 File Offset: 0x00004939
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
