using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200004B RID: 75
	public class DestroyEffectsOvernight : NightSystem
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x000067E9 File Offset: 0x000049E9
		protected override void Initialise()
		{
			base.Initialise();
			this.Effects = base.GetEntityQuery(new ComponentType[] { typeof(CDestroyEffectOvernight) });
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000681C File Offset: 0x00004A1C
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(this.Effects);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00003BE9 File Offset: 0x00001DE9
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040000A2 RID: 162
		private EntityQuery Effects;
	}
}
