using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000547 RID: 1351
	public class EnsureWater : GameSystemBase
	{
		// Token: 0x06000F71 RID: 3953 RVA: 0x00041E44 File Offset: 0x00040044
		protected override void OnUpdate()
		{
			Entity entity;
			base.GetOrCreate<SWaterLevel>(out entity);
			if (!base.Has<CPersistThroughSceneChanges>(entity))
			{
				base.EntityManager.AddComponent<CPersistThroughSceneChanges>(entity);
			}
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
