using System;
using System.Runtime.InteropServices;
using MessagePack;
using Platforms;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000013 RID: 19
	[Serializable]
	public class GrantExpView : UpdatableObjectView<GrantExpView.ViewData>
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00004396 File Offset: 0x00002596
		protected override void UpdateData(GrantExpView.ViewData data)
		{
			if (Session.NetworkedPlayState != NetworkedPlayState.Client)
			{
				return;
			}
			GrantExp.GrantExpFromMultiplayer(data.Amount, data.ExpIdentifier, data.HeatDish, data.HeatLevel);
		}

		// Token: 0x02000014 RID: 20
		public class UpdateView : IncrementalViewSystemBase<GrantExpView.ViewData>
		{
			// Token: 0x06000036 RID: 54 RVA: 0x000043C8 File Offset: 0x000025C8
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000039 RID: 57 RVA: 0x000044AD File Offset: 0x000026AD
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = GrantExpView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600003A RID: 58 RVA: 0x000044E4 File Offset: 0x000026E4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CExpChange>(),
					ComponentType.ReadOnly<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000020 RID: 32
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000021 RID: 33
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000015 RID: 21
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600003B RID: 59 RVA: 0x00004557 File Offset: 0x00002757
				public void OriginalLambdaBody(Entity e, ref CExpChange exp, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(e, ref exp, in view);
				}

				// Token: 0x0600003C RID: 60 RVA: 0x00004570 File Offset: 0x00002770
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600003D RID: 61 RVA: 0x000045B4 File Offset: 0x000027B4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_exp.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x0600003E RID: 62 RVA: 0x00004627 File Offset: 0x00002827
				public void ScheduleTimeInitialize(GrantExpView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600003F RID: 63 RVA: 0x00004640 File Offset: 0x00002840
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000022 RID: 34
				public GrantExpView.UpdateView hostInstance;

				// Token: 0x04000023 RID: 35
				private GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000024 RID: 36
				[NativeDisableUnsafePtrRestriction]
				private unsafe GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000025 RID: 37
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000016 RID: 22
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000040 RID: 64 RVA: 0x00004661 File Offset: 0x00002861
					public void ScheduleTimeInitialize(GrantExpView.UpdateView componentSystem)
					{
						this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_exp.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000041 RID: 65 RVA: 0x0000468C File Offset: 0x0000288C
					public GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new GrantExpView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_exp = this.forParameter_exp.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000026 RID: 38
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_e;

					// Token: 0x04000027 RID: 39
					private LambdaParameterValueProvider_IComponentData<CExpChange> forParameter_exp;

					// Token: 0x04000028 RID: 40
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x02000017 RID: 23
					public struct Runtimes
					{
						// Token: 0x04000029 RID: 41
						public LambdaParameterValueProvider_Entity.Runtime runtime_e;

						// Token: 0x0400002A RID: 42
						public LambdaParameterValueProvider_IComponentData<CExpChange>.Runtime runtime_exp;

						// Token: 0x0400002B RID: 43
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x02000018 RID: 24
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<GrantExpView.ViewData>
		{
			// Token: 0x06000042 RID: 66 RVA: 0x000046E6 File Offset: 0x000028E6
			public bool IsChangedFrom(GrantExpView.ViewData check)
			{
				return false;
			}

			// Token: 0x0400002C RID: 44
			[Key(0)]
			public int Amount;

			// Token: 0x0400002D RID: 45
			[Key(1)]
			public int ExpIdentifier;

			// Token: 0x0400002E RID: 46
			[Key(2)]
			public int HeatDish;

			// Token: 0x0400002F RID: 47
			[Key(3)]
			public int HeatLevel;
		}
	}
}
