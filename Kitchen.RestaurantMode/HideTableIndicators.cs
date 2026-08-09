using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200006E RID: 110
	public class HideTableIndicators : DaySystem
	{
		// Token: 0x06000161 RID: 353 RVA: 0x00007F34 File Offset: 0x00006134
		protected override void Initialise()
		{
			base.Initialise();
			this.Indicators = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CTableSetIndicator) }).None(new ComponentType[] { typeof(CHideView) }) });
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00007FA8 File Offset: 0x000061A8
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CHideView>(this.Indicators);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007FC9 File Offset: 0x000061C9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000F4 RID: 244
		private EntityQuery Indicators;
	}
}
