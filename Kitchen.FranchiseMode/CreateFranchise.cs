using System;
using Kitchen.Layouts;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200008A RID: 138
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateFranchise : GenericSystemBase
	{
		// Token: 0x06000195 RID: 405 RVA: 0x00009F00 File Offset: 0x00008100
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00009F10 File Offset: 0x00008110
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_4.GetSingleton<SCreateScene>().Type != SceneType.Franchise)
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SCreateScene_4.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
			base.MarkTransitionStageCompleted();
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SFranchiseMarker),
				typeof(SGameplayMarker),
				typeof(CGamePauseBlock)
			});
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SLoadoutStatus) });
			base.EntityManager.SetComponentData<SLoadoutStatus>(entity, new SLoadoutStatus
			{
				Required = SLoadoutStatus.RequiredActions.Check
			});
			Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SLayout),
				typeof(CLayoutOccupant),
				typeof(CLayoutRoomTile),
				typeof(CLayoutFeature)
			});
			LayoutBlueprint layoutBlueprint = base.Data.ReferableObjects.FranchiseLayout.Build(0);
			layoutBlueprint.ToEntity(base.EntityManager, entity2);
			if (!base.Has<CFrontDoorMarker>(entity2))
			{
				base.EntityManager.AddComponentData<CFrontDoorMarker>(entity2, new CFrontDoorMarker
				{
					Location = new Vector3(1f, 0f, 1f)
				});
			}
			else
			{
				base.EntityManager.SetComponentData<CFrontDoorMarker>(entity2, new CFrontDoorMarker
				{
					Location = new Vector3(1f, 0f, 1f)
				});
			}
			Bounds worldBounds = layoutBlueprint.GetWorldBounds();
			worldBounds.Expand(1f);
			this.AddBoundPoint(worldBounds.center + new Vector3(worldBounds.extents.x + 1f, 0f, worldBounds.extents.z - 0.5f));
			this.AddBoundPoint(worldBounds.center + new Vector3(worldBounds.extents.x + 1f, 0f, -worldBounds.extents.z - 1.5f));
			this.AddBoundPoint(worldBounds.center + new Vector3(-worldBounds.extents.x - 1f, 0f, worldBounds.extents.z - 0.5f));
			this.AddBoundPoint(worldBounds.center + new Vector3(-worldBounds.extents.x - 1f, 0f, -worldBounds.extents.z - 1.5f));
			Entity entity3 = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CLayoutView>(entity3, new CLayoutView
			{
				Layout = entity2
			});
			base.EntityManager.AddComponentData<CPosition>(entity3, Vector3.zero);
			base.EntityManager.AddComponentData<CRequiresView>(entity3, ViewType.FranchiseFloorplan);
			Entity entity4 = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CRequestSave>(entity4, new CRequestSave
			{
				SaveType = SaveType.Auto
			});
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000A3DC File Offset: 0x000085DC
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

		// Token: 0x06000198 RID: 408 RVA: 0x0000A468 File Offset: 0x00008668
		private void CreateStartSelector()
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[] { typeof(SBeginGameSelector) });
			base.EntityManager.AddComponentData<CGroupSelector>(entity, new CGroupSelector
			{
				Bounds = new Bounds(LobbyPositionAnchors.StartMarker, new Vector3(6f, 10f, 2f))
			});
			base.EntityManager.AddComponentData<CMaintainInView>(entity, new CMaintainInView
			{
				Radius = 4f
			});
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.GroupSelector
			});
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000A526 File Offset: 0x00008726
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_4 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
		}

		// Token: 0x0400015B RID: 347
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_4;
	}
}
