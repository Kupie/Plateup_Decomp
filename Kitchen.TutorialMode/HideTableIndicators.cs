using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000039 RID: 57
	public class HideTableIndicators : TutorialSystem
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00005BB8 File Offset: 0x00003DB8
		protected override void Initialise()
		{
			base.Initialise();
			this.Indicators = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CTableSetIndicator) }).None(new ComponentType[] { typeof(CHideView) }) });
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005C2C File Offset: 0x00003E2C
		protected override void OnUpdate()
		{
			base.EntityManager.AddComponent<CHideView>(this.Indicators);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000028EC File Offset: 0x00000AEC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000088 RID: 136
		private EntityQuery Indicators;
	}
}
