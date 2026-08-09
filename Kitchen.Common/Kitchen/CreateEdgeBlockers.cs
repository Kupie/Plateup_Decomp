using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200018F RID: 399
	public class CreateEdgeBlockers : GenericSystemBase
	{
		// Token: 0x06000542 RID: 1346 RVA: 0x00015C06 File Offset: 0x00013E06
		protected override void OnUpdate()
		{
			if (!base.Has<CreateEdgeBlockers.SLeftBlocker>())
			{
				this.Create(false);
			}
			if (!base.Has<CreateEdgeBlockers.SRightBlocker>())
			{
				this.Create(true);
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00015C28 File Offset: 0x00013E28
		private void Create(bool is_right = false)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity();
			entityManager = base.EntityManager;
			entityManager.AddComponentData<CPosition>(entity, new CPosition((float)(is_right ? 1 : 0), 0.5f, 0f));
			entityManager = base.EntityManager;
			entityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				ViewMode = ViewMode.Screen,
				Type = (is_right ? ViewType.RightUIBlocker : ViewType.LeftUIBlocker)
			});
			entityManager = base.EntityManager;
			entityManager.AddComponent<CPersistThroughSceneChanges>(entity);
			if (is_right)
			{
				entityManager = base.EntityManager;
				entityManager.AddComponent<CreateEdgeBlockers.SRightBlocker>(entity);
			}
			if (!is_right)
			{
				entityManager = base.EntityManager;
				entityManager.AddComponent<CreateEdgeBlockers.SLeftBlocker>(entity);
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x02000190 RID: 400
		private struct SLeftBlocker : IComponentData
		{
		}

		// Token: 0x02000191 RID: 401
		private struct SRightBlocker : IComponentData
		{
		}
	}
}
