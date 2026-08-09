using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001AB RID: 427
	public class PauseBlocker : GenericSystemBase
	{
		// Token: 0x06000588 RID: 1416 RVA: 0x00016BA0 File Offset: 0x00014DA0
		protected override void Initialise()
		{
			base.Initialise();
			this.BlockPrevents = base.GetEntityQuery(new ComponentType[] { typeof(PauseBlocker.CPreventPauseScreenDim) });
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CPosition),
				typeof(PauseBlocker.SPauseScreenDim),
				typeof(CRequiresView),
				typeof(CPersistThroughSceneChanges)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.PauseBlocker,
				ViewMode = ViewMode.Screen
			});
			base.EntityManager.SetComponentData<CPosition>(entity, new CPosition(new Vector3(0.5f, 0.5f, 0f)));
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00016C9C File Offset: 0x00014E9C
		protected override void OnUpdate()
		{
			bool flag = base.Time.IsPaused && this.BlockPrevents.IsEmpty;
			Entity singletonEntity = this._SingletonEntityQuery_SPauseScreenDim_0.GetSingletonEntity();
			if (base.HasComponent<CHideView>(singletonEntity))
			{
				if (flag)
				{
					base.EntityManager.RemoveComponent<CHideView>(singletonEntity);
					return;
				}
			}
			else if (!flag)
			{
				base.EntityManager.AddComponent<CHideView>(singletonEntity);
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00016D45 File Offset: 0x00014F45
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SPauseScreenDim_0 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<PauseBlocker.SPauseScreenDim>() });
		}

		// Token: 0x040004B2 RID: 1202
		private EntityQuery BlockPrevents;

		// Token: 0x040004B3 RID: 1203
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPauseScreenDim_0;

		// Token: 0x020001AC RID: 428
		private struct SPauseScreenDim : IComponentData
		{
		}

		// Token: 0x020001AD RID: 429
		public struct CPreventPauseScreenDim : IComponentData
		{
		}
	}
}
