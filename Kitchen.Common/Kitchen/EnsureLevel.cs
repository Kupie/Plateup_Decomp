using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200046E RID: 1134
	public class EnsureLevel : GenericSystemBase
	{
		// Token: 0x06000C6E RID: 3182 RVA: 0x00038674 File Offset: 0x00036874
		protected override void Initialise()
		{
			base.Initialise();
			this.PlayerLevels = base.GetEntityQuery(new ComponentType[] { typeof(SPlayerLevel) });
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000386A4 File Offset: 0x000368A4
		protected override void OnUpdate()
		{
			if (this.PlayerLevels.CalculateEntityCount() == 1)
			{
				return;
			}
			if (this.PlayerLevels.IsEmpty)
			{
				base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SPlayerLevel),
					typeof(CPersistThroughSceneChanges)
				});
				return;
			}
			using (NativeArray<SPlayerLevel> nativeArray = this.PlayerLevels.ToComponentDataArray<SPlayerLevel>(Allocator.Temp))
			{
				SPlayerLevel splayerLevel = default(SPlayerLevel);
				foreach (SPlayerLevel splayerLevel2 in nativeArray)
				{
					splayerLevel.Level = Mathf.Max(splayerLevel2.Level, splayerLevel.Level);
					splayerLevel.ExpProgress = Mathf.Max(splayerLevel2.ExpProgress, splayerLevel.ExpProgress);
				}
				base.EntityManager.DestroyEntity(this.PlayerLevels);
				Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
				{
					typeof(SPlayerLevel),
					typeof(CPersistThroughSceneChanges)
				});
				base.EntityManager.SetComponentData<SPlayerLevel>(entity, splayerLevel);
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000BC4 RID: 3012
		private EntityQuery PlayerLevels;
	}
}
