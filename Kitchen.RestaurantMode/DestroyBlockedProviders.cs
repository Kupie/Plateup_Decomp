using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000187 RID: 391
	public class DestroyBlockedProviders : RestaurantSystem
	{
		// Token: 0x06000504 RID: 1284 RVA: 0x00016C74 File Offset: 0x00014E74
		protected override void Initialise()
		{
			base.Initialise();
			this.Blockers = base.GetEntityQuery(new ComponentType[] { typeof(CBlockedIngredient) });
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00016CA4 File Offset: 0x00014EA4
		protected override void OnUpdate()
		{
			DestroyBlockedProviders.<>c__DisplayClass2_0 CS$<>8__locals1 = default(DestroyBlockedProviders.<>c__DisplayClass2_0);
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.blockers = this.Blockers.ToComponentDataArray<CBlockedIngredient>(Allocator.Temp);
			try
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0);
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
			finally
			{
				((IDisposable)CS$<>8__locals1.blockers).Dispose();
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00016D88 File Offset: 0x00014F88
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = DestroyBlockedProviders.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00016DAC File Offset: 0x00014FAC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadOnly<CItemProvider>() };
			entityQueryDesc.None = new ComponentType[] { ComponentType.ReadWrite<CDynamicItemProvider>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x040003AE RID: 942
		private EntityQuery Blockers;

		// Token: 0x040003AF RID: 943
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x040003B0 RID: 944
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000189 RID: 393
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x0600050B RID: 1291 RVA: 0x00016E48 File Offset: 0x00015048
			internal void OriginalLambdaBody(Entity e, in CItemProvider provider)
			{
				foreach (CBlockedIngredient cblockedIngredient in this.blockers)
				{
					CItemProvider citemProvider = provider;
					if (citemProvider.Matches(cblockedIngredient.Item))
					{
						this.<>4__this.EntityManager.DestroyEntity(e);
					}
				}
			}

			// Token: 0x0600050C RID: 1292 RVA: 0x00016EC0 File Offset: 0x000150C0
			public void ReadFromDisplayClass(ref DestroyBlockedProviders.<>c__DisplayClass2_0 displayClass)
			{
				this.blockers = displayClass.blockers;
				this.<>4__this = displayClass.<>4__this;
			}

			// Token: 0x0600050D RID: 1293 RVA: 0x00016EDA File Offset: 0x000150DA
			public void WriteToDisplayClass(ref DestroyBlockedProviders.<>c__DisplayClass2_0 displayClass)
			{
				displayClass.blockers = this.blockers;
				displayClass.<>4__this = this.<>4__this;
			}

			// Token: 0x0600050F RID: 1295 RVA: 0x00016F08 File Offset: 0x00015108
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CItemProvider citemProvider2;
				CItemProvider citemProvider = ptr.runtime_provider.For(entity, out citemProvider2);
				UnsafeUtility.AsRef<DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, in citemProvider);
			}

			// Token: 0x06000510 RID: 1296 RVA: 0x00016F64 File Offset: 0x00015164
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000511 RID: 1297 RVA: 0x00016FAD File Offset: 0x000151AD
			public void ScheduleTimeInitialize(DestroyBlockedProviders componentSystem, ref DestroyBlockedProviders.<>c__DisplayClass2_0 displayClass)
			{
				this.ReadFromDisplayClass(ref displayClass);
			}

			// Token: 0x040003B3 RID: 947
			public NativeArray<CBlockedIngredient> blockers;

			// Token: 0x040003B4 RID: 948
			public DestroyBlockedProviders <>4__this;

			// Token: 0x040003B5 RID: 949
			private DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x040003B6 RID: 950
			[NativeDisableUnsafePtrRestriction]
			private unsafe DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x040003B7 RID: 951
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200018A RID: 394
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000512 RID: 1298 RVA: 0x00016FB6 File Offset: 0x000151B6
				public void ScheduleTimeInitialize(DestroyBlockedProviders componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_provider.ScheduleTimeInitialize(componentSystem, true);
				}

				// Token: 0x06000513 RID: 1299 RVA: 0x00016FD4 File Offset: 0x000151D4
				public DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(DestroyBlockedProviders.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_provider = this.forParameter_provider.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x040003B8 RID: 952
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x040003B9 RID: 953
				[ReadOnly]
				private LambdaParameterValueProvider_IComponentData<CItemProvider> forParameter_provider;

				// Token: 0x0200018B RID: 395
				public struct Runtimes
				{
					// Token: 0x040003BA RID: 954
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x040003BB RID: 955
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x040003BC RID: 956
					public LambdaParameterValueProvider_IComponentData<CItemProvider>.StructuralChangeRuntime runtime_provider;
				}
			}
		}
	}
}
