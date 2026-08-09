using System;
using Kitchen.Layouts;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000004 RID: 4
	[UpdateInGroup(typeof(ChangeModeGroup))]
	public class CreateTutorial : GenericSystemBase
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002380 File Offset: 0x00000580
		protected override void Initialise()
		{
			base.Initialise();
			base.RequireSingletonForUpdate<SCreateScene>();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002390 File Offset: 0x00000590
		protected override void OnUpdate()
		{
			if (this._SingletonEntityQuery_SCreateScene_1.GetSingleton<SCreateScene>().Type != SceneType.Tutorial)
			{
				return;
			}
			Entity singletonEntity = this._SingletonEntityQuery_SCreateScene_1.GetSingletonEntity();
			base.EntityManager.DestroyEntity(singletonEntity);
			base.MarkTransitionStageCompleted();
			base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(STutorialSystemMarker),
				typeof(STutorialMarker),
				typeof(SGameplayMarker),
				typeof(CGamePauseBlock)
			});
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(SLayout),
				typeof(CLayoutOccupant),
				typeof(CLayoutRoomTile),
				typeof(CLayoutFeature)
			});
			LayoutBlueprint layoutBlueprint = LayoutBlueprint.Blank(12, 8, RoomType.Unassigned);
			layoutBlueprint.ToEntity(base.EntityManager, entity);
			EntityManager entityManager = base.EntityManager;
			Entity entity2 = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity2, new CCreateAppliance
			{
				ID = AssetReference.TutorialFloor
			});
			entityManager.SetComponentData<CPosition>(entity2, new CPosition(Vector3.zero));
			Bounds worldBounds = layoutBlueprint.GetWorldBounds();
			worldBounds.Expand(1f);
			this.AddBoundPoint(worldBounds.center + new Vector3(worldBounds.extents.x + 1f, 0f, worldBounds.extents.z));
			this.AddBoundPoint(worldBounds.center + new Vector3(worldBounds.extents.x + 1f, 0f, -worldBounds.extents.z + 1f));
			this.AddBoundPoint(worldBounds.center + new Vector3(-worldBounds.extents.x - 1f, 0f, worldBounds.extents.z));
			this.AddBoundPoint(worldBounds.center + new Vector3(-worldBounds.extents.x - 1f, 0f, -worldBounds.extents.z + 1f));
			base.Set<KeepOutsideEntitiesInView.SLockView>();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000270C File Offset: 0x0000090C
		protected Entity Create(Appliance appliance, Vector3 location, Vector3 facing)
		{
			EntityManager entityManager = base.EntityManager;
			Entity entity = entityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCreateAppliance),
				typeof(CPosition)
			});
			entityManager.SetComponentData<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = appliance.ID
			});
			entityManager.SetComponentData<CPosition>(entity, new CPosition(location, quaternion.LookRotation(facing, new float3(0f, 1f, 0f))));
			base.TileManager.SetOccupant(location, entity, OccupancyLayer.Default);
			return entity;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000027BC File Offset: 0x000009BC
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

		// Token: 0x0600000C RID: 12 RVA: 0x00002850 File Offset: 0x00000A50
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_SCreateScene_1 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SCreateScene>() });
		}

		// Token: 0x04000003 RID: 3
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SCreateScene_1;
	}
}
