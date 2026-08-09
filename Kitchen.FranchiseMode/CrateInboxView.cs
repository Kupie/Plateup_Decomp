using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class CrateInboxView : UpdatableObjectView<CrateInboxView.ViewData>
	{
		// Token: 0x06000093 RID: 147 RVA: 0x00004938 File Offset: 0x00002B38
		protected override void UpdateData(CrateInboxView.ViewData data)
		{
			for (int i = 0; i < this.Crates.Count; i++)
			{
				this.Crates[i].SetActive(i < data.Amount);
			}
		}

		// Token: 0x04000072 RID: 114
		[SerializeField]
		[Header("References")]
		private List<GameObject> Crates = new List<GameObject>();

		// Token: 0x02000030 RID: 48
		public class UpdateView : IncrementalViewSystemBase<CrateInboxView.ViewData>
		{
			// Token: 0x06000095 RID: 149 RVA: 0x00004988 File Offset: 0x00002B88
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000098 RID: 152 RVA: 0x00004A5F File Offset: 0x00002C5F
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CrateInboxView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000099 RID: 153 RVA: 0x00004A94 File Offset: 0x00002C94
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCrateInbox>(),
					ComponentType.ReadOnly<CItemHolder>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000073 RID: 115
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000074 RID: 116
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000031 RID: 49
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600009A RID: 154 RVA: 0x00004B17 File Offset: 0x00002D17
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CCrateInbox inbox, [In] ref CItemHolder holder)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in inbox, in holder);
				}

				// Token: 0x0600009B RID: 155 RVA: 0x00004B38 File Offset: 0x00002D38
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600009C RID: 156 RVA: 0x00004B7C File Offset: 0x00002D7C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_inbox.For(i), runtimes.runtime_holder.For(i));
					}
				}

				// Token: 0x0600009D RID: 157 RVA: 0x00004C0D File Offset: 0x00002E0D
				public void ScheduleTimeInitialize(CrateInboxView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600009E RID: 158 RVA: 0x00004C28 File Offset: 0x00002E28
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000075 RID: 117
				public CrateInboxView.UpdateView hostInstance;

				// Token: 0x04000076 RID: 118
				private CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000077 RID: 119
				[NativeDisableUnsafePtrRestriction]
				private unsafe CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000078 RID: 120
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000032 RID: 50
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600009F RID: 159 RVA: 0x00004C4C File Offset: 0x00002E4C
					public void ScheduleTimeInitialize(CrateInboxView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_inbox.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_holder.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060000A0 RID: 160 RVA: 0x00004C9C File Offset: 0x00002E9C
					public CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CrateInboxView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_inbox = this.forParameter_inbox.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_holder = this.forParameter_holder.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000079 RID: 121
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400007A RID: 122
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400007B RID: 123
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400007C RID: 124
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCrateInbox> forParameter_inbox;

					// Token: 0x0400007D RID: 125
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CItemHolder> forParameter_holder;

					// Token: 0x02000033 RID: 51
					public struct Runtimes
					{
						// Token: 0x0400007E RID: 126
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400007F RID: 127
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000080 RID: 128
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000081 RID: 129
						public LambdaParameterValueProvider_IComponentData<CCrateInbox>.Runtime runtime_inbox;

						// Token: 0x04000082 RID: 130
						public LambdaParameterValueProvider_IComponentData<CItemHolder>.Runtime runtime_holder;
					}
				}
			}
		}

		// Token: 0x02000034 RID: 52
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CrateInboxView.ViewData>
		{
			// Token: 0x060000A1 RID: 161 RVA: 0x00004D22 File Offset: 0x00002F22
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CrateInboxView>(false);
			}

			// Token: 0x060000A2 RID: 162 RVA: 0x00004D2B File Offset: 0x00002F2B
			public bool IsChangedFrom(CrateInboxView.ViewData check)
			{
				return this.Amount != check.Amount;
			}

			// Token: 0x04000083 RID: 131
			[Key(0)]
			public int Amount;
		}
	}
}
