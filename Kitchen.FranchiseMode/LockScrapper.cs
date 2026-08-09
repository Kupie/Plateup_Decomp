using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200001E RID: 30
	public class LockScrapper : GenericSystemBase
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003903 File Offset: 0x00001B03
		protected override void Initialise()
		{
			base.Initialise();
			this.Scrappers = base.GetEntityQuery(new ComponentType[] { typeof(CFranchiseScrapper) });
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003934 File Offset: 0x00001B34
		protected override void OnUpdate()
		{
			SFranchiseSelector sfranchiseSelector;
			if (!base.Require<SFranchiseSelector>(out sfranchiseSelector))
			{
				return;
			}
			if (base.Has<CFranchiseItem>(sfranchiseSelector.SelectedFranchise))
			{
				base.EntityManager.RemoveComponent<CPreventUse>(this.Scrappers);
				return;
			}
			base.EntityManager.AddComponent<CPreventUse>(this.Scrappers);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000398B File Offset: 0x00001B8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400004E RID: 78
		private EntityQuery Scrappers;
	}
}
