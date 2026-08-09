using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000199 RID: 409
	public abstract class SourcelessIndicatorManager<T> : IndicatorManager where T : struct, IComponentData
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x000034D0 File Offset: 0x000016D0
		protected override void Initialise()
		{
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00016160 File Offset: 0x00014360
		protected override EntityQuery GetCandidateQuery()
		{
			return default(EntityQuery);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00016178 File Offset: 0x00014378
		protected override void OnUpdate()
		{
			Entity entity;
			if (base.TryGetSingletonEntity<T>(out entity))
			{
				if (this.ShouldLoseIndicator(default(Entity)))
				{
					this.DestroyIndicator(entity, default(Entity));
					return;
				}
			}
			else
			{
				entity = this.CreateIndicator(default(Entity));
				if (entity != default(Entity))
				{
					base.EntityManager.AddComponentData<CHasIndicator>(entity, new CHasIndicator
					{
						Indicator = entity
					});
					return;
				}
				Debug.LogWarning(string.Format("Failed to create indicator ({0})", this));
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00016204 File Offset: 0x00014404
		protected override Entity CreateIndicator(Entity source)
		{
			Entity entity = base.CreateIndicator(default(Entity));
			base.EntityManager.AddComponent<T>(entity);
			return entity;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001623A File Offset: 0x0001443A
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
