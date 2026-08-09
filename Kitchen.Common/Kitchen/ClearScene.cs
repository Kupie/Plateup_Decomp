using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000320 RID: 800
	[UpdateInGroup(typeof(GameTransitionsCleanupGroup))]
	public class ClearScene : GenericSystemBase
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x0002A789 File Offset: 0x00028989
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SClearScene>();
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0002A798 File Offset: 0x00028998
		protected override void OnUpdate()
		{
			base.EntityManager.DestroyEntity(base.GetEntityQuery(new EntityQueryDesc[]
			{
				new EntityQueryDesc
				{
					None = new ComponentType[]
					{
						typeof(CPersistThroughSceneChanges),
						typeof(CSceneChangeData),
						typeof(SPerformSceneTransition)
					}
				}
			}));
			base.EntityManager.RemoveComponent(base.GetEntityQuery(new ComponentType[] { typeof(CSceneChangeData) }), typeof(CSceneChangeData));
			base.MarkTransitionStageCompleted();
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00002661 File Offset: 0x00000861
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}
	}
}
