using System;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000011 RID: 17
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreatePostgame : GenericSystemBase
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00003E19 File Offset: 0x00002019
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003E28 File Offset: 0x00002028
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_18.GetSingleton<SCreateScene>().Type != SceneType.Postgame)
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SCreateScene_18.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPostgameFirstFrameMarker) });
			base.GetCommandBuffer(ECB.End).DestroyEntity(entity);
			base.MarkTransitionStageCompleted();
			base.Set<SPreventSaving>();
			Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CPosition),
				typeof(CNewsUIView),
				typeof(CCaptureInput),
				typeof(CGamePauseBlock)
			});
			base.EntityManager.SetComponentData<CRequiresView>(entity2, new CRequiresView
			{
				Type = ViewType.NewsUI,
				ViewMode = ViewMode.Screen
			});
			base.EntityManager.SetComponentData<CPosition>(entity2, new CPosition(new Vector3(0.5f, 0f, 0f)));
			base.EntityManager.SetComponentData<CCaptureInput>(entity2, new CCaptureInput
			{
				AllUsers = true
			});
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SLayout),
				typeof(CLayoutOccupant),
				typeof(CLayoutRoomTile),
				typeof(CLayoutFeature)
			});
			base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPostgameMarker) });
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SNewsList.Marker),
				typeof(SNewsList)
			});
			this.AddBoundPoint(new Vector3(4f, 0f, 4f));
			this.AddBoundPoint(new Vector3(-4f, 0f, 4f));
			this.AddBoundPoint(new Vector3(4f, 0f, -4f));
			this.AddBoundPoint(new Vector3(-4f, 0f, -4f));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000041D0 File Offset: 0x000023D0
		private void AddBoundPoint(Vector3 p)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CRequiresView),
				typeof(CMaintainInView),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Marker
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(p));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004264 File Offset: 0x00002464
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_18 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
		}

		// Token: 0x0400001D RID: 29
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_18;
	}
}
