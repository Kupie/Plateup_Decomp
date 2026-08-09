using System;
using KitchenData;
using MessagePack;
using Shapes;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class ExpTrackView : UpdatableObjectView<ExpTrackView.ViewData>
	{
		// Token: 0x0600036D RID: 877 RVA: 0x00014CDC File Offset: 0x00012EDC
		protected override void UpdateData(ExpTrackView.ViewData data)
		{
			float progressPercent = ProgressionHelpers.GetProgressPercent(data.Level, data.Experience);
			if (this.Label != null)
			{
				this.Label.text = GameData.Main.GlobalLocalisation["LEVEL", new object[] { data.Level + 1 }];
			}
			if (this.Line != null)
			{
				this.Line.End = new Vector3(progressPercent, 0f, 0f);
			}
		}

		// Token: 0x0400031C RID: 796
		[Header("References")]
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x0400031D RID: 797
		[SerializeField]
		private Line Line;

		// Token: 0x0200012E RID: 302
		public class UpdateView : IncrementalViewSystemBase<ExpTrackView.ViewData>
		{
			// Token: 0x0600036F RID: 879 RVA: 0x00014D70 File Offset: 0x00012F70
			protected override void OnUpdate()
			{
				ExpTrackView.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(ExpTrackView.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.level = base.GetOrDefault<SPlayerLevel>();
				ForEachLambdaJobDescription entities = base.Entities;
				ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000371 RID: 881 RVA: 0x00014E2C File Offset: 0x0001302C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ExpTrackView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000372 RID: 882 RVA: 0x00014E64 File Offset: 0x00013064
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CExpViewer>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400031E RID: 798
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400031F RID: 799
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000130 RID: 304
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000375 RID: 885 RVA: 0x00014EEC File Offset: 0x000130EC
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView view, in CExpViewer xp)
				{
					this.<>4__this.SendUpdate(view.Identifier, new ExpTrackView.ViewData
					{
						Level = this.level.Level,
						Experience = this.level.ExpProgress
					}, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x06000376 RID: 886 RVA: 0x00014F39 File Offset: 0x00013139
				public void ReadFromDisplayClass(ref ExpTrackView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.level = displayClass.level;
				}

				// Token: 0x06000377 RID: 887 RVA: 0x00014F53 File Offset: 0x00013153
				public void WriteToDisplayClass(ref ExpTrackView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.level = this.level;
				}

				// Token: 0x06000378 RID: 888 RVA: 0x00014F70 File Offset: 0x00013170
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000379 RID: 889 RVA: 0x00014FB4 File Offset: 0x000131B4
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_view.For(i);
						CExpViewer cexpViewer = runtimes.runtime_xp.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cexpViewer);
					}
				}

				// Token: 0x0600037A RID: 890 RVA: 0x0001503E File Offset: 0x0001323E
				public void ScheduleTimeInitialize(ExpTrackView.UpdateView componentSystem, ref ExpTrackView.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600037B RID: 891 RVA: 0x00015058 File Offset: 0x00013258
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000322 RID: 802
				public ExpTrackView.UpdateView <>4__this;

				// Token: 0x04000323 RID: 803
				public SPlayerLevel level;

				// Token: 0x04000324 RID: 804
				private ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000325 RID: 805
				[NativeDisableUnsafePtrRestriction]
				private unsafe ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000326 RID: 806
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000131 RID: 305
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600037C RID: 892 RVA: 0x00015079 File Offset: 0x00013279
					public void ScheduleTimeInitialize(ExpTrackView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_xp.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600037D RID: 893 RVA: 0x000150B0 File Offset: 0x000132B0
					public ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ExpTrackView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_xp = this.forParameter_xp.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000327 RID: 807
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000328 RID: 808
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000329 RID: 809
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0400032A RID: 810
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CExpViewer> forParameter_xp;

					// Token: 0x02000132 RID: 306
					public struct Runtimes
					{
						// Token: 0x0400032B RID: 811
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400032C RID: 812
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400032D RID: 813
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x0400032E RID: 814
						public LambdaParameterValueProvider_IComponentData_Tag<CExpViewer>.Runtime runtime_xp;
					}
				}
			}
		}

		// Token: 0x02000133 RID: 307
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ExpTrackView.ViewData>
		{
			// Token: 0x0600037E RID: 894 RVA: 0x00015121 File Offset: 0x00013321
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ExpTrackView>(false);
			}

			// Token: 0x0600037F RID: 895 RVA: 0x0001512A File Offset: 0x0001332A
			public bool IsChangedFrom(ExpTrackView.ViewData check)
			{
				return this.Level != check.Level || this.Experience != check.Experience;
			}

			// Token: 0x0400032F RID: 815
			[Key(0)]
			public int Level;

			// Token: 0x04000330 RID: 816
			[Key(2)]
			public int Experience;
		}
	}
}
