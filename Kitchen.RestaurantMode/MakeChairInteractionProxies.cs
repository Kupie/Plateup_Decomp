using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000278 RID: 632
	public class MakeChairInteractionProxies : RestaurantSystem
	{
		// Token: 0x0600078B RID: 1931 RVA: 0x000257A0 File Offset: 0x000239A0
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0);
			<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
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
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000258A5 File Offset: 0x00023AA5
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = MakeChairInteractionProxies.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000258CC File Offset: 0x00023ACC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CApplianceChair>(),
				ComponentType.ReadWrite<CInteractionProxy>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000637 RID: 1591
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000638 RID: 1592
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000279 RID: 633
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000790 RID: 1936 RVA: 0x0002593F File Offset: 0x00023B3F
			public void OriginalLambdaBody(Entity e, ref CApplianceChair chair, ref CInteractionProxy proxy)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref chair, ref proxy);
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x0002596C File Offset: 0x00023B6C
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CApplianceChair capplianceChair2;
				CApplianceChair capplianceChair = ptr.runtime_chair.For(entity, out capplianceChair2);
				CInteractionProxy cinteractionProxy2;
				CInteractionProxy cinteractionProxy = ptr.runtime_proxy.For(entity, out cinteractionProxy2);
				UnsafeUtility.AsRef<MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref capplianceChair, ref cinteractionProxy);
				ptr.runtime_chair.WriteBack(entity, ref capplianceChair, ref capplianceChair2);
				ptr.runtime_proxy.WriteBack(entity, ref cinteractionProxy, ref cinteractionProxy2);
			}

			// Token: 0x06000793 RID: 1939 RVA: 0x00025A10 File Offset: 0x00023C10
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000794 RID: 1940 RVA: 0x00025A59 File Offset: 0x00023C59
			public void ScheduleTimeInitialize(MakeChairInteractionProxies componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000639 RID: 1593
			public MakeChairInteractionProxies hostInstance;

			// Token: 0x0400063A RID: 1594
			private MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x0400063B RID: 1595
			[NativeDisableUnsafePtrRestriction]
			private unsafe MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x0400063C RID: 1596
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200027A RID: 634
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000795 RID: 1941 RVA: 0x00025A62 File Offset: 0x00023C62
				public void ScheduleTimeInitialize(MakeChairInteractionProxies componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_chair.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_proxy.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000796 RID: 1942 RVA: 0x00025A8C File Offset: 0x00023C8C
				public MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(MakeChairInteractionProxies.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_chair = this.forParameter_chair.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_proxy = this.forParameter_proxy.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x0400063D RID: 1597
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x0400063E RID: 1598
				private LambdaParameterValueProvider_IComponentData<CApplianceChair> forParameter_chair;

				// Token: 0x0400063F RID: 1599
				private LambdaParameterValueProvider_IComponentData<CInteractionProxy> forParameter_proxy;

				// Token: 0x0200027B RID: 635
				public struct Runtimes
				{
					// Token: 0x04000640 RID: 1600
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000641 RID: 1601
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000642 RID: 1602
					public LambdaParameterValueProvider_IComponentData<CApplianceChair>.StructuralChangeRuntime runtime_chair;

					// Token: 0x04000643 RID: 1603
					public LambdaParameterValueProvider_IComponentData<CInteractionProxy>.StructuralChangeRuntime runtime_proxy;
				}
			}
		}
	}
}
