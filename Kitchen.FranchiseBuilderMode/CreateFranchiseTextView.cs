using System;
using System.Runtime.InteropServices;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class CreateFranchiseTextView : UpdatableObjectView<CreateFranchiseTextView.ViewData>
	{
		// Token: 0x0600008A RID: 138 RVA: 0x00004818 File Offset: 0x00002A18
		protected override void UpdateData(CreateFranchiseTextView.ViewData view_data)
		{
			if (view_data.IsScrapMode)
			{
				this.Text.text = base.Localisation["BUILDER_SCRAP", new object[] { view_data.ExpValue }];
				this.Text.color = this.Scrap;
				return;
			}
			if (view_data.CardCount > 3)
			{
				this.Text.text = base.Localisation["BUILDER_REMOVE_SOME", new object[] { view_data.CardCount, 3 }];
				this.Text.color = this.Error;
				return;
			}
			if (view_data.CardCount < 3)
			{
				this.Text.text = base.Localisation["BUILDER_ADD_SOME", new object[] { view_data.CardCount, 3 }];
				this.Text.color = this.Error;
				return;
			}
			this.Text.text = base.Localisation["BUILDER_CREATE_FRANCHISE"];
			this.Text.color = this.Ready;
		}

		// Token: 0x04000064 RID: 100
		[SerializeField]
		[Header("Configuration")]
		private Color Error;

		// Token: 0x04000065 RID: 101
		[SerializeField]
		private Color Ready;

		// Token: 0x04000066 RID: 102
		[SerializeField]
		private Color Scrap;

		// Token: 0x04000067 RID: 103
		[Header("References")]
		[SerializeField]
		private TextMeshPro Text;

		// Token: 0x0200002B RID: 43
		public class UpdateView : IncrementalViewSystemBase<CreateFranchiseTextView.ViewData>
		{
			// Token: 0x0600008C RID: 140 RVA: 0x00004948 File Offset: 0x00002B48
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				ForEachLambdaJobDescription entities2 = base.Entities;
				CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
			}

			// Token: 0x06000090 RID: 144 RVA: 0x00004AC4 File Offset: 0x00002CC4
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CreateFranchiseTextView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this.<>OnUpdate_LambdaJob1_entityQuery = CreateFranchiseTextView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
				CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			}

			// Token: 0x06000091 RID: 145 RVA: 0x00004B34 File Offset: 0x00002D34
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SCreateFranchiseSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000092 RID: 146 RVA: 0x00004BA8 File Offset: 0x00002DA8
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SClaimExpSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000068 RID: 104
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000069 RID: 105
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0400006A RID: 106
			private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

			// Token: 0x0400006B RID: 107
			private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

			// Token: 0x0200002C RID: 44
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000093 RID: 147 RVA: 0x00004C1B File Offset: 0x00002E1B
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref SCreateFranchiseSelector selector)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in selector);
				}

				// Token: 0x06000094 RID: 148 RVA: 0x00004C38 File Offset: 0x00002E38
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000095 RID: 149 RVA: 0x00004C7C File Offset: 0x00002E7C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x06000096 RID: 150 RVA: 0x00004CFE File Offset: 0x00002EFE
				public void ScheduleTimeInitialize(CreateFranchiseTextView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000097 RID: 151 RVA: 0x00004D18 File Offset: 0x00002F18
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400006C RID: 108
				public CreateFranchiseTextView.UpdateView hostInstance;

				// Token: 0x0400006D RID: 109
				private CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400006E RID: 110
				[NativeDisableUnsafePtrRestriction]
				private unsafe CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400006F RID: 111
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200002D RID: 45
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000098 RID: 152 RVA: 0x00004D39 File Offset: 0x00002F39
					public void ScheduleTimeInitialize(CreateFranchiseTextView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000099 RID: 153 RVA: 0x00004D70 File Offset: 0x00002F70
					public CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000070 RID: 112
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000071 RID: 113
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000072 RID: 114
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000073 RID: 115
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SCreateFranchiseSelector> forParameter_selector;

					// Token: 0x0200002E RID: 46
					public struct Runtimes
					{
						// Token: 0x04000074 RID: 116
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000075 RID: 117
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000076 RID: 118
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000077 RID: 119
						public LambdaParameterValueProvider_IComponentData<SCreateFranchiseSelector>.Runtime runtime_selector;
					}
				}
			}

			// Token: 0x0200002F RID: 47
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
			{
				// Token: 0x0600009A RID: 154 RVA: 0x00004DE1 File Offset: 0x00002FE1
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref SClaimExpSelector selector)
				{
					this.hostInstance.<OnUpdate>b__0_1(entity, entityInQueryIndex, in linked_view, in selector);
				}

				// Token: 0x0600009B RID: 155 RVA: 0x00004E00 File Offset: 0x00003000
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600009C RID: 156 RVA: 0x00004E44 File Offset: 0x00003044
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x0600009D RID: 157 RVA: 0x00004EC6 File Offset: 0x000030C6
				public void ScheduleTimeInitialize(CreateFranchiseTextView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600009E RID: 158 RVA: 0x00004EE0 File Offset: 0x000030E0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000078 RID: 120
				public CreateFranchiseTextView.UpdateView hostInstance;

				// Token: 0x04000079 RID: 121
				private CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400007A RID: 122
				[NativeDisableUnsafePtrRestriction]
				private unsafe CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400007B RID: 123
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000030 RID: 48
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600009F RID: 159 RVA: 0x00004F01 File Offset: 0x00003101
					public void ScheduleTimeInitialize(CreateFranchiseTextView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060000A0 RID: 160 RVA: 0x00004F38 File Offset: 0x00003138
					public CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CreateFranchiseTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400007C RID: 124
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400007D RID: 125
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400007E RID: 126
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400007F RID: 127
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<SClaimExpSelector> forParameter_selector;

					// Token: 0x02000031 RID: 49
					public struct Runtimes
					{
						// Token: 0x04000080 RID: 128
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000081 RID: 129
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000082 RID: 130
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000083 RID: 131
						public LambdaParameterValueProvider_IComponentData<SClaimExpSelector>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x02000032 RID: 50
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CreateFranchiseTextView.ViewData>
		{
			// Token: 0x060000A1 RID: 161 RVA: 0x00004FA9 File Offset: 0x000031A9
			public bool IsChangedFrom(CreateFranchiseTextView.ViewData check)
			{
				return this.CardCount != check.CardCount || this.ExpValue != check.ExpValue || this.IsScrapMode != check.IsScrapMode;
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x00004FDA File Offset: 0x000031DA
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CreateFranchiseTextView>(false);
			}

			// Token: 0x04000084 RID: 132
			[Key(0)]
			public int CardCount;

			// Token: 0x04000085 RID: 133
			[Key(1)]
			public int ExpValue;

			// Token: 0x04000086 RID: 134
			[Key(2)]
			public bool IsScrapMode;
		}
	}
}
