using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200000C RID: 12
	public class EnsureAchievementMarker : GenericSystemBase
	{
		// Token: 0x06000019 RID: 25 RVA: 0x00002614 File Offset: 0x00000814
		protected override void OnUpdate()
		{
			if (base.HasSingleton<SAchievementMarker>())
			{
				return;
			}
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponent<SAchievementMarker>(entity);
			base.EntityManager.AddComponent<CPersistThroughSceneChanges>(entity);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
