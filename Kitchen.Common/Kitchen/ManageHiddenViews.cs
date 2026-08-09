using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200057E RID: 1406
	public class ManageHiddenViews : GenericSystemBase
	{
		// Token: 0x060010D0 RID: 4304 RVA: 0x00046A3C File Offset: 0x00044C3C
		protected override void Initialise()
		{
			base.Initialise();
			this.UnhiddenViews = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CHideView),
				typeof(CLinkedView)
			});
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x00046A90 File Offset: 0x00044C90
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CRemoveView>(this.UnhiddenViews);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000E21 RID: 3617
		private EntityQuery UnhiddenViews;
	}
}
