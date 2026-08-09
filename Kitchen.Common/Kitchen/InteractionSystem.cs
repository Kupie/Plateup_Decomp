using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000124 RID: 292
	[UpdateInGroup(typeof(InteractionGroup))]
	public abstract class InteractionSystem : GenericSystemBase
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual InteractionMode RequiredMode
		{
			get
			{
				return InteractionMode.Items;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
		protected virtual InteractionType RequiredType
		{
			get
			{
				return InteractionType.Act;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool AllowActOrGrab
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool AllowAnyMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000332 RID: 818 RVA: 0x000031ED File Offset: 0x000013ED
		protected virtual bool RequirePress
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool RequireHold
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool AllowTransferOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000335 RID: 821
		protected abstract bool IsPossible(ref InteractionData data);

		// Token: 0x06000336 RID: 822
		protected abstract void Perform(ref InteractionData data);

		// Token: 0x06000337 RID: 823 RVA: 0x000031ED File Offset: 0x000013ED
		protected virtual bool BeforeRun()
		{
			return true;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x000034D0 File Offset: 0x000016D0
		protected virtual void AfterRun()
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00002676 File Offset: 0x00000876
		protected virtual bool UseImmediateContext
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
		protected virtual bool ShouldAct(ref InteractionData interaction_data)
		{
			bool flag = this.RequiredType == interaction_data.Attempt.Type || (this.AllowActOrGrab && (interaction_data.Attempt.Type == InteractionType.Act || interaction_data.Attempt.Type == InteractionType.Grab));
			bool flag2 = !this.RequirePress || !interaction_data.Attempt.IsHeld;
			bool flag3 = !this.RequireHold || interaction_data.Attempt.IsHeld;
			return flag && flag2 && flag3;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000E176 File Offset: 0x0000C376
		protected virtual EntityContext CreateContext()
		{
			if (this.UseImmediateContext)
			{
				return new EntityContext(base.EntityManager, new EntityCommandBuffer(Allocator.TempJob));
			}
			return new EntityContext(base.EntityManager, base.GetCommandBuffer(ECB.PostInteraction));
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000E1A4 File Offset: 0x0000C3A4
		protected virtual void CompleteContext(EntityContext ctx)
		{
			if (this.UseImmediateContext)
			{
				ctx.Playback();
				ctx.Dispose();
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		protected override void OnUpdate()
		{
			if (!this.BeforeRun())
			{
				return;
			}
			this.Context = this.CreateContext();
			ForEachLambdaJobDescription entities = base.Entities;
			InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0);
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
			this.CompleteContext(this.Context);
			this.AfterRun();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000E348 File Offset: 0x0000C548
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this.<>OnUpdate_LambdaJob0_entityQuery = InteractionSystem.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
			this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000E36C File Offset: 0x0000C56C
		public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
		{
			EntityQueryDesc[] array = new EntityQueryDesc[1];
			EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
			array[0] = entityQueryDesc;
			entityQueryDesc.All = new ComponentType[] { ComponentType.ReadWrite<CAttemptingInteraction>() };
			return componentSystem.GetEntityQuery(array);
		}

		// Token: 0x04000301 RID: 769
		protected EntityContext Context;

		// Token: 0x04000302 RID: 770
		private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

		// Token: 0x04000303 RID: 771
		private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

		// Token: 0x02000125 RID: 293
		[DOTSCompilerGenerated]
		private struct <>c__DisplayClass_OnUpdate_LambdaJob0
		{
			// Token: 0x06000342 RID: 834 RVA: 0x0000E3CF File Offset: 0x0000C5CF
			public void OriginalLambdaBody(Entity player, ref CAttemptingInteraction attempt)
			{
				this.hostInstance.<OnUpdate>b__24_0(player, ref attempt);
			}

			// Token: 0x06000344 RID: 836 RVA: 0x0000E3F8 File Offset: 0x0000C5F8
			public unsafe static void PerformLambda(void* jobStructPtr, void* runtimesPtr, Entity entity)
			{
				ref InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes ptr = ref UnsafeUtility.AsRef<InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes>(runtimesPtr);
				Entity entity2 = ptr.runtime_player.For(entity);
				CAttemptingInteraction cattemptingInteraction2;
				CAttemptingInteraction cattemptingInteraction = ptr.runtime_attempt.For(entity, out cattemptingInteraction2);
				UnsafeUtility.AsRef<InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobStructPtr).OriginalLambdaBody(entity2, ref cattemptingInteraction);
				ptr.runtime_attempt.WriteBack(entity, ref cattemptingInteraction, ref cattemptingInteraction2);
			}

			// Token: 0x06000345 RID: 837 RVA: 0x0000E46C File Offset: 0x0000C66C
			public unsafe void Execute(ComponentSystemBase componentSystem, EntityQuery query)
			{
				InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteWithStructuralChanges(componentSystem, query);
				this._runtimes = &runtimes;
				runtimes._entityProvider.IterateEntities((void*)(&this), (void*)this._runtimes, InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0._performLambdaDelegate);
			}

			// Token: 0x06000346 RID: 838 RVA: 0x0000E4B5 File Offset: 0x0000C6B5
			public void ScheduleTimeInitialize(InteractionSystem componentSystem)
			{
				this.hostInstance = componentSystem;
			}

			// Token: 0x04000304 RID: 772
			public InteractionSystem hostInstance;

			// Token: 0x04000305 RID: 773
			private InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

			// Token: 0x04000306 RID: 774
			[NativeDisableUnsafePtrRestriction]
			private unsafe InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

			// Token: 0x04000307 RID: 775
			public static StructuralChangeEntityProvider.PerformLambdaDelegate _performLambdaDelegate = new StructuralChangeEntityProvider.PerformLambdaDelegate(InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.PerformLambda);

			// Token: 0x02000126 RID: 294
			private struct LambdaParameterValueProviders
			{
				// Token: 0x06000347 RID: 839 RVA: 0x0000E4BE File Offset: 0x0000C6BE
				public void ScheduleTimeInitialize(InteractionSystem componentSystem)
				{
					this.forParameter_player.ScheduleTimeInitialize(componentSystem, true);
					this.forParameter_attempt.ScheduleTimeInitialize(componentSystem, false);
				}

				// Token: 0x06000348 RID: 840 RVA: 0x0000E4DC File Offset: 0x0000C6DC
				public InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteWithStructuralChanges(ComponentSystemBase p0, EntityQuery p1)
				{
					InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = default(InteractionSystem.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes);
					runtimes._entityProvider.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_player = this.forParameter_player.PrepareToExecuteWithStructuralChanges(p0, p1);
					runtimes.runtime_attempt = this.forParameter_attempt.PrepareToExecuteWithStructuralChanges(p0, p1);
					return runtimes;
				}

				// Token: 0x04000308 RID: 776
				[ReadOnly]
				private LambdaParameterValueProvider_Entity forParameter_player;

				// Token: 0x04000309 RID: 777
				private LambdaParameterValueProvider_IComponentData<CAttemptingInteraction> forParameter_attempt;

				// Token: 0x02000127 RID: 295
				public struct Runtimes
				{
					// Token: 0x0400030A RID: 778
					public StructuralChangeEntityProvider _entityProvider;

					// Token: 0x0400030B RID: 779
					public LambdaParameterValueProvider_Entity.StructuralChangeRuntime runtime_player;

					// Token: 0x0400030C RID: 780
					public LambdaParameterValueProvider_IComponentData<CAttemptingInteraction>.StructuralChangeRuntime runtime_attempt;
				}
			}
		}
	}
}
