using System;
using KitchenData;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine.AI;

namespace Kitchen
{
	// Token: 0x0200027C RID: 636
	[UpdateInGroup(typeof(TableUpdatesGroup))]
	[UpdateBefore(typeof(AssembleTableSets))]
	public class MarkPathableHostStands : RestaurantTableUpdateSystem
	{
		// Token: 0x06000797 RID: 1943 RVA: 0x00025AFC File Offset: 0x00023CFC
		protected override void OnUpdate()
		{
			MarkPathableHostStands.<>c__DisplayClass1_0 CS$<>8__locals1 = default(MarkPathableHostStands.<>c__DisplayClass1_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.spec = this._SingletonEntityQuery_SPerformTableUpdate_63.GetSingleton<SPerformTableUpdate>();
			ForEachLambdaJobDescription entities = base.Entities;
			MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x06000799 RID: 1945 RVA: 0x00025BDC File Offset: 0x00023DDC
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MarkPathableHostStands.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this._SingletonEntityQuery_SPerformTableUpdate_63 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SPerformTableUpdate>() });
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00025C34 File Offset: 0x00023E34
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CPosition>() };
			entityQueryDesc.Any = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceHostStand>(),
				ComponentType.ReadWrite<CApplianceRequiresPathable>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000644 RID: 1604
		private NavMeshPath Path = new NavMeshPath();

		// Token: 0x04000645 RID: 1605
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000646 RID: 1606
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000647 RID: 1607
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_SPerformTableUpdate_63;

		// Token: 0x0200027E RID: 638
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600079D RID: 1949 RVA: 0x00025CE0 File Offset: 0x00023EE0
			internal void OriginalLambdaBody(Entity e, in CPosition pos)
			{
				bool flag = false;
				Entity occupant = this.<>4__this.TileManager.GetOccupant(pos.ForwardPosition, OccupancyLayer.Default);
				if (!((occupant != default(Entity)) & this.<>4__this.Has<CAppliance>(occupant) & !this.<>4__this.Has<CApplianceChair>(occupant) & !this.<>4__this.Has<CApplianceGhostChair>(occupant) & !this.<>4__this.Has<CLetter>(occupant) & !this.<>4__this.Has<CApplianceBlueprint>(occupant) & !this.<>4__this.Has<CDestroyApplianceAtDay>(occupant)) && this.<>4__this.TileManager.CanReach(pos, pos.ForwardPosition, false))
				{
					this.<>4__this.Set<CEmptyAhead>(e);
					NavMesh.CalculatePath(this.spec.PathingSource, pos.ForwardPosition, -1, this.<>4__this.Path);
					flag = this.<>4__this.Path.status == NavMeshPathStatus.PathComplete;
				}
				else
				{
					this.<>4__this.EntityManager.RemoveComponent(e, typeof(CEmptyAhead));
				}
				if (flag)
				{
					this.<>4__this.Set<CPathable>(e);
					return;
				}
				this.<>4__this.EntityManager.RemoveComponent(e, typeof(CPathable));
			}

			// Token: 0x0600079E RID: 1950 RVA: 0x00025E43 File Offset: 0x00024043
			public void ReadFromDisplayClass(ref MarkPathableHostStands.<>c__DisplayClass1_0 displayClass)
			{
				this.<>4__this = displayClass.<>4__this;
				this.spec = displayClass.spec;
			}

			// Token: 0x0600079F RID: 1951 RVA: 0x00025E5D File Offset: 0x0002405D
			public void WriteToDisplayClass(ref MarkPathableHostStands.<>c__DisplayClass1_0 displayClass)
			{
				displayClass.<>4__this = this.<>4__this;
				displayClass.spec = this.spec;
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x00025E8C File Offset: 0x0002408C
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CPosition cposition2;
				CPosition cposition = ptr.runtime_pos.For(entity, out cposition2);
				UnsafeUtility.AsRef<MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in cposition);
			}

			// Token: 0x060007A2 RID: 1954 RVA: 0x00025EE8 File Offset: 0x000240E8
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060007A3 RID: 1955 RVA: 0x00025F31 File Offset: 0x00024131
			public void ScheduleTimeInitialize(MarkPathableHostStands componentSystem, ref MarkPathableHostStands.<>c__DisplayClass1_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x0400064A RID: 1610
			public MarkPathableHostStands <>4__this;

			// Token: 0x0400064B RID: 1611
			public SPerformTableUpdate spec;

			// Token: 0x0400064C RID: 1612
			private MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400064D RID: 1613
			[NativeDisableUnsafePtrRestriction]
			private unsafe MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400064E RID: 1614
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200027F RID: 639
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060007A4 RID: 1956 RVA: 0x00025F3A File Offset: 0x0002413A
				public void ScheduleTimeInitialize(MarkPathableHostStands componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060007A5 RID: 1957 RVA: 0x00025F58 File Offset: 0x00024158
				public MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(MarkPathableHostStands.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_pos = this.forParameter_pos.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400064F RID: 1615
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000650 RID: 1616
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

				// Token: 0x02000280 RID: 640
				public struct Runtimes
				{
					// Token: 0x04000651 RID: 1617
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000652 RID: 1618
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000653 RID: 1619
					public LambdaParameterValueProvider_IComponentData<CPosition>.StructuralChangeRuntime runtime_pos;
				}
			}
		}
	}
}
