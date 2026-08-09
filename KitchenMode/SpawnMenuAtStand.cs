using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x020003CA RID: 970
	public class SpawnMenuAtStand : GameSystemBase
	{
		// Token: 0x06000A84 RID: 2692 RVA: 0x0002B198 File Offset: 0x00029398
		protected override void OnUpdate()
		{
			SpawnMenuAtStand.<>c__DisplayClass0_0 CS$<>8__locals1 = default(SpawnMenuAtStand.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.menu_id = base.Data.ReferableObjects.Menu;
			ForEachLambdaJobDescription entities = base.Entities;
			SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
			base.CompleteDependency();
			EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
			this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob.Execute(this, entityQuery);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob0_profilerMarker.End();
			}
			<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0002B254 File Offset: 0x00029454
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = SpawnMenuAtStand.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x0002B278 File Offset: 0x00029478
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<COccupiedByGroup>(),
				ComponentType.ReadOnly<CItemHolder>(),
				ComponentType.ReadOnly<CApplianceHostStand>(),
				ComponentType.ReadOnly<CPosition>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000A03 RID: 2563
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000A04 RID: 2564
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x020003CC RID: 972
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000A8A RID: 2698 RVA: 0x0002B320 File Offset: 0x00029520
			internal void OriginalLambdaBody(Entity e, ref COccupiedByGroup occupied, in CItemHolder holding, in CApplianceHostStand stand, in CPosition pos)
			{
				if (stand.Automatic)
				{
					return;
				}
				if (holding.HeldItem != default(Entity))
				{
					return;
				}
				if (!this._ComponentDataFromEntity_CCustomerGroup_0.HasComponent(occupied.Group))
				{
					return;
				}
				if (this._ComponentDataFromEntity_CAssignedMenu_1.HasComponent(occupied.Group))
				{
					return;
				}
				Entity entity = this.<>4__this.EntityManager.CreateEntity();
				this.<>4__this.EntityManager.AddComponentData<CCreateItem>(entity, new CCreateItem
				{
					ID = this.menu_id,
					Holder = e
				});
				this.<>4__this.EntityManager.AddComponentData<CMenu>(entity, new CMenu
				{
					Group = occupied.Group
				});
				this.<>4__this.EntityManager.AddComponentData<CAssignedMenu>(occupied.Group, new CAssignedMenu
				{
					Menu = entity
				});
				this.<>4__this.EntityManager.SetComponentData<CItemHolder>(e, new CItemHolder
				{
					HeldItem = entity
				});
			}

			// Token: 0x06000A8B RID: 2699 RVA: 0x0002B43D File Offset: 0x0002963D
			public void ReadFromDisplayClass(ref SpawnMenuAtStand.<>c__DisplayClass0_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.menu_id = displayClass.menu_id;
			}

			// Token: 0x06000A8C RID: 2700 RVA: 0x0002B457 File Offset: 0x00029657
			public void WriteToDisplayClass(ref SpawnMenuAtStand.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.menu_id = this.menu_id;
			}

			// Token: 0x06000A8E RID: 2702 RVA: 0x0002B484 File Offset: 0x00029684
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				COccupiedByGroup coccupiedByGroup2;
				COccupiedByGroup coccupiedByGroup = ptr.runtime_occupied.For(entity, out coccupiedByGroup2);
				CItemHolder citemHolder2;
				CItemHolder citemHolder = ptr.runtime_holding.For(entity, out citemHolder2);
				CApplianceHostStand capplianceHostStand2;
				CApplianceHostStand capplianceHostStand = ptr.runtime_stand.For(entity, out capplianceHostStand2);
				CPosition cposition2;
				CPosition cposition = ptr.runtime_pos.For(entity, out cposition2);
				UnsafeUtility.AsRef<SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref coccupiedByGroup, in citemHolder, in capplianceHostStand, in cposition);
				ptr.runtime_occupied.WriteBack(entity, ref coccupiedByGroup, ref coccupiedByGroup2);
			}

			// Token: 0x06000A8F RID: 2703 RVA: 0x0002B548 File Offset: 0x00029748
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000A90 RID: 2704 RVA: 0x0002B591 File Offset: 0x00029791
			public void ScheduleTimeInitialize(SpawnMenuAtStand componentSystem, ref SpawnMenuAtStand.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
				this._ComponentDataFromEntity_CCustomerGroup_0 = componentSystem.GetComponentDataFromEntity<CCustomerGroup>(true);
				this._ComponentDataFromEntity_CAssignedMenu_1 = componentSystem.GetComponentDataFromEntity<CAssignedMenu>(true);
			}

			// Token: 0x04000A07 RID: 2567
			public SpawnMenuAtStand <>4__this;

			// Token: 0x04000A08 RID: 2568
			public int menu_id;

			// Token: 0x04000A09 RID: 2569
			[ReadOnly]
			[NoAlias]
			private ComponentDataFromEntity<CCustomerGroup> _ComponentDataFromEntity_CCustomerGroup_0;

			// Token: 0x04000A0A RID: 2570
			[NoAlias]
			[ReadOnly]
			private ComponentDataFromEntity<CAssignedMenu> _ComponentDataFromEntity_CAssignedMenu_1;

			// Token: 0x04000A0B RID: 2571
			private SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000A0C RID: 2572
			[NativeDisableUnsafePtrRestriction]
			private unsafe SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000A0D RID: 2573
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x020003CD RID: 973
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000A91 RID: 2705 RVA: 0x0002B5B4 File Offset: 0x000297B4
				public void ScheduleTimeInitialize(SpawnMenuAtStand componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_occupied.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_holding.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_stand.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000A92 RID: 2706 RVA: 0x0002B604 File Offset: 0x00029804
				public SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(SpawnMenuAtStand.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_occupied = this.forParameter_occupied.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_holding = this.forParameter_holding.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_stand = this.forParameter_stand.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_pos = this.forParameter_pos.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000A0E RID: 2574
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000A0F RID: 2575
				private LambdaParameterValueProvider_IComponentData<COccupiedByGroup> forParameter_occupied;

				// Token: 0x04000A10 RID: 2576
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holding;

				// Token: 0x04000A11 RID: 2577
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CApplianceHostStand> forParameter_stand;

				// Token: 0x04000A12 RID: 2578
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x020003CE RID: 974
				public struct Runtimes
				{
					// Token: 0x04000A13 RID: 2579
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000A14 RID: 2580
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000A15 RID: 2581
					public LambdaParameterValueProvider_IComponentData<COccupiedByGroup>.StructuralChangeRuntime runtime_occupied;

					// Token: 0x04000A16 RID: 2582
					public LambdaParameterValueProvider_IComponentData<CItemHolder>.StructuralChangeRuntime runtime_holding;

					// Token: 0x04000A17 RID: 2583
					public LambdaParameterValueProvider_IComponentData<CApplianceHostStand>.StructuralChangeRuntime runtime_stand;

					// Token: 0x04000A18 RID: 2584
					public LambdaParameterValueProvider_IComponentData<CPosition>.StructuralChangeRuntime runtime_pos;
				}
			}
		}
	}
}
