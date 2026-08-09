using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000428 RID: 1064
	[UpdateInGroup(typeof(PostResolveSatisfactionsGroup))]
	public abstract class PostResolveSatisfactionSystem : GenericSystemBase
	{
		// Token: 0x06000BB3 RID: 2995 RVA: 0x00030BC4 File Offset: 0x0002EDC4
		protected override void OnUpdate()
		{
			ForEachLambdaJobDescription entities = base.Entities;
			PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0);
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
			ForEachLambdaJobDescription entities2 = base.Entities;
			PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1);
			<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
			base.CompleteDependency();
			EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
			this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
			try
			{
				<>c__DisplayClass_OnUpdate_LambdaJob2.Execute(this, entityQuery2);
			}
			finally
			{
				this.<>OnUpdate_LambdaJob1_profilerMarker.End();
			}
		}

		// Token: 0x06000BB4 RID: 2996
		protected abstract void HandleSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref COrderAcceptance details);

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0000224F File Offset: 0x0000044F
		protected virtual void HandlePartialSatisfiedOrder(CItemTransferAccept acceptance, CItemTransferProposal proposal, ref CPartialOrderAcceptance details)
		{
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00030D48 File Offset: 0x0002EF48
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = PostResolveSatisfactionSystem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			this.<>OnUpdate_LambdaJob1_entityQuery = PostResolveSatisfactionSystem.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
			this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00030D88 File Offset: 0x0002EF88
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<COrderAcceptance>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00030DEC File Offset: 0x0002EFEC
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CPartialOrderAcceptance>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000B1A RID: 2842
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000B1B RID: 2843
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x04000B1C RID: 2844
		private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

		// Token: 0x04000B1D RID: 2845
		private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

		// Token: 0x02000429 RID: 1065
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000BBC RID: 3004 RVA: 0x00030E4F File Offset: 0x0002F04F
			public void OriginalLambdaBody(Entity e, ref COrderAcceptance details)
			{
				this.hostInstance.<OnUpdate>b__0_0(e, ref details);
			}

			// Token: 0x06000BBE RID: 3006 RVA: 0x00030E78 File Offset: 0x0002F078
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				COrderAcceptance corderAcceptance2;
				COrderAcceptance corderAcceptance = ptr.runtime_details.For(entity, out corderAcceptance2);
				UnsafeUtility.AsRef<PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref corderAcceptance);
				ptr.runtime_details.WriteBack(entity, ref corderAcceptance, ref corderAcceptance2);
			}

			// Token: 0x06000BBF RID: 3007 RVA: 0x00030EEC File Offset: 0x0002F0EC
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000BC0 RID: 3008 RVA: 0x00030F35 File Offset: 0x0002F135
			public void ScheduleTimeInitialize(PostResolveSatisfactionSystem componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000B1E RID: 2846
			public PostResolveSatisfactionSystem hostInstance;

			// Token: 0x04000B1F RID: 2847
			private PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B20 RID: 2848
			[NativeDisableUnsafePtrRestriction]
			private unsafe PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B21 RID: 2849
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x0200042A RID: 1066
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000BC1 RID: 3009 RVA: 0x00030F3E File Offset: 0x0002F13E
				public void ScheduleTimeInitialize(PostResolveSatisfactionSystem componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_details.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000BC2 RID: 3010 RVA: 0x00030F5C File Offset: 0x0002F15C
				public PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_details = this.forParameter_details.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000B22 RID: 2850
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B23 RID: 2851
				private LambdaParameterValueProvider_IComponentData<COrderAcceptance> forParameter_details;

				// Token: 0x0200042B RID: 1067
				public struct Runtimes
				{
					// Token: 0x04000B24 RID: 2852
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000B25 RID: 2853
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000B26 RID: 2854
					public LambdaParameterValueProvider_IComponentData<COrderAcceptance>.StructuralChangeRuntime runtime_details;
				}
			}
		}

		// Token: 0x0200042C RID: 1068
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob1
		{
			// Token: 0x06000BC3 RID: 3011 RVA: 0x00030FB3 File Offset: 0x0002F1B3
			public void OriginalLambdaBody(Entity e, ref CPartialOrderAcceptance details)
			{
				this.hostInstance.<OnUpdate>b__0_1(e, ref details);
			}

			// Token: 0x06000BC5 RID: 3013 RVA: 0x00030FDC File Offset: 0x0002F1DC
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_e.For(entity);
				CPartialOrderAcceptance cpartialOrderAcceptance2;
				CPartialOrderAcceptance cpartialOrderAcceptance = ptr.runtime_details.For(entity, out cpartialOrderAcceptance2);
				UnsafeUtility.AsRef<PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobStructPtr).OriginalLambdaBody(entity2, ref cpartialOrderAcceptance);
				ptr.runtime_details.WriteBack(entity, ref cpartialOrderAcceptance, ref cpartialOrderAcceptance2);
			}

			// Token: 0x06000BC6 RID: 3014 RVA: 0x00031050 File Offset: 0x0002F250
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1._performLambdaDelegate);
			}

			// Token: 0x06000BC7 RID: 3015 RVA: 0x00031099 File Offset: 0x0002F299
			public void ScheduleTimeInitialize(PostResolveSatisfactionSystem componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000B27 RID: 2855
			public PostResolveSatisfactionSystem hostInstance;

			// Token: 0x04000B28 RID: 2856
			private PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000B29 RID: 2857
			[NativeDisableUnsafePtrRestriction]
			private unsafe PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000B2A RID: 2858
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.PerformLambda);

			// Token: 0x0200042D RID: 1069
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000BC8 RID: 3016 RVA: 0x000310A2 File Offset: 0x0002F2A2
				public void ScheduleTimeInitialize(PostResolveSatisfactionSystem componentSystem)
				{
					this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_details.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000BC9 RID: 3017 RVA: 0x000310C0 File Offset: 0x0002F2C0
				public PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = default(PostResolveSatisfactionSystem.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_e = this.forParameter_e.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_details = this.forParameter_details.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000B2B RID: 2859
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_e;

				// Token: 0x04000B2C RID: 2860
				private LambdaParameterValueProvider_IComponentData<CPartialOrderAcceptance> forParameter_details;

				// Token: 0x0200042E RID: 1070
				public struct Runtimes
				{
					// Token: 0x04000B2D RID: 2861
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x04000B2E RID: 2862
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_e;

					// Token: 0x04000B2F RID: 2863
					public LambdaParameterValueProvider_IComponentData<CPartialOrderAcceptance>.StructuralChangeRuntime runtime_details;
				}
			}
		}
	}
}
