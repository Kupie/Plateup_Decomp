using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x0200065B RID: 1627
	public class InstantProcessToolCooldown : GameSystemBase
	{
		// Token: 0x060012AD RID: 4781 RVA: 0x000509B8 File Offset: 0x0004EBB8
		protected override void OnUpdate()
		{
			InstantProcessToolCooldown.<>c__DisplayClass0_0 CS$<>8__locals1 = default(InstantProcessToolCooldown.<>c__DisplayClass0_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.dt = base.Time.DeltaTime;
			ForEachLambdaJobDescription entities = base.Entities;
			InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0);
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

		// Token: 0x060012AF RID: 4783 RVA: 0x00050A70 File Offset: 0x0004EC70
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InstantProcessToolCooldown.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00050A94 File Offset: 0x0004EC94
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[]
			{
				ComponentType.ReadWrite<CInstantProcessToolOnCooldown>(),
				ComponentType.ReadOnly<CInstantProcessTool>()
			};
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x0400125F RID: 4703
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04001260 RID: 4704
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x0200065D RID: 1629
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x060012B3 RID: 4787 RVA: 0x00050B1C File Offset: 0x0004ED1C
			internal void OriginalLambdaBody(Entity e, ref CInstantProcessToolOnCooldown cooldown, in CInstantProcessTool tool)
			{
				cooldown.ProgressSeconds += this.dt;
				if (cooldown.ProgressSeconds >= tool.CooldownSeconds)
				{
					this.<>4__this.EntityManager.RemoveComponent<CInstantProcessToolOnCooldown>(e);
				}
			}

			// Token: 0x060012B4 RID: 4788 RVA: 0x00050B5C File Offset: 0x0004ED5C
			public void ReadFromDisplayClass(ref InstantProcessToolCooldown.<>c__DisplayClass0_0 displayClass)
			{
				this.dt = displayClass.dt;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x060012B5 RID: 4789 RVA: 0x00050B76 File Offset: 0x0004ED76
			public void WriteToDisplayClass(ref InstantProcessToolCooldown.<>c__DisplayClass0_0 displayClass)
			{
				displayClass.dt = this.dt;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x060012B7 RID: 4791 RVA: 0x00050BA4 File Offset: 0x0004EDA4
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CInstantProcessToolOnCooldown cinstantProcessToolOnCooldown2;
				CInstantProcessToolOnCooldown cinstantProcessToolOnCooldown = ptr.runtime_cooldown.For(entity, out cinstantProcessToolOnCooldown2);
				CInstantProcessTool cinstantProcessTool2;
				CInstantProcessTool cinstantProcessTool = ptr.runtime_tool.For(entity, out cinstantProcessTool2);
				UnsafeUtility.AsRef<InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cinstantProcessToolOnCooldown, in cinstantProcessTool);
				ptr.runtime_cooldown.WriteBack(entity, ref cinstantProcessToolOnCooldown, ref cinstantProcessToolOnCooldown2);
			}

			// Token: 0x060012B8 RID: 4792 RVA: 0x00050C30 File Offset: 0x0004EE30
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x060012B9 RID: 4793 RVA: 0x00050C79 File Offset: 0x0004EE79
			public void ScheduleTimeInitialize(InstantProcessToolCooldown componentSystem, ref InstantProcessToolCooldown.<>c__DisplayClass0_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x04001263 RID: 4707
			public float dt;

			// Token: 0x04001264 RID: 4708
			public InstantProcessToolCooldown <>4__this;

			// Token: 0x04001265 RID: 4709
			private InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04001266 RID: 4710
			[NativeDisableUnsafePtrRestriction]
			private unsafe InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04001267 RID: 4711
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200065E RID: 1630
			private struct LambdaParameterValueProviders
			{
				// Token: 0x060012BA RID: 4794 RVA: 0x00050C82 File Offset: 0x0004EE82
				public void ScheduleTimeInitialize(InstantProcessToolCooldown componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_cooldown.ScheduleTimeInitialize(componentSystem, false);
					this.forParameter_tool.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x060012BB RID: 4795 RVA: 0x00050CAC File Offset: 0x0004EEAC
				public InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InstantProcessToolCooldown.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_cooldown = this.forParameter_cooldown.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_tool = this.forParameter_tool.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04001268 RID: 4712
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04001269 RID: 4713
				private LambdaParameterValueProvider_IComponentData<CInstantProcessToolOnCooldown> forParameter_cooldown;

				// Token: 0x0400126A RID: 4714
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CInstantProcessTool> forParameter_tool;

				// Token: 0x0200065F RID: 1631
				public struct Runtimes
				{
					// Token: 0x0400126B RID: 4715
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400126C RID: 4716
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x0400126D RID: 4717
					public LambdaParameterValueProvider_IComponentData<CInstantProcessToolOnCooldown>.StructuralChangeRuntime runtime_cooldown;

					// Token: 0x0400126E RID: 4718
					public LambdaParameterValueProvider_IComponentData<CInstantProcessTool>.StructuralChangeRuntime runtime_tool;
				}
			}
		}
	}
}
