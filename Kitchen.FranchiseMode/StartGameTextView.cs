using System;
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
	// Token: 0x02000118 RID: 280
	[Serializable]
	public class StartGameTextView : UpdatableObjectView<StartGameTextView.ViewData>
	{
		// Token: 0x0600032F RID: 815 RVA: 0x000138E8 File Offset: 0x00011AE8
		protected override void UpdateData(StartGameTextView.ViewData view_data)
		{
			if (view_data.Actions == SLoadoutStatus.RequiredActions.None)
			{
				this.Text.text = base.Localisation["BEGIN_READY"];
				this.Text.color = this.Ready;
				return;
			}
			if ((view_data.Actions & SLoadoutStatus.RequiredActions.PickSaveSlot) != SLoadoutStatus.RequiredActions.None)
			{
				this.Text.text = base.Localisation["BEGIN_NO_EMPTY_SAVE_SLOTS"];
				this.Text.color = this.Error;
				return;
			}
			if ((view_data.Actions & SLoadoutStatus.RequiredActions.DuplicateDishFranchise) != SLoadoutStatus.RequiredActions.None)
			{
				this.Text.text = base.Localisation["BEGIN_DUPLICATE_DISH"];
				this.Text.color = this.Error;
				return;
			}
			if ((view_data.Actions & SLoadoutStatus.RequiredActions.Check) != SLoadoutStatus.RequiredActions.None)
			{
				this.Text.text = "";
				return;
			}
			this.Text.text = base.Localisation["BEGIN_COMPLETE_PLAN"];
			this.Text.color = this.Error;
		}

		// Token: 0x040002E0 RID: 736
		[Header("Configuration")]
		[SerializeField]
		private Color Error;

		// Token: 0x040002E1 RID: 737
		[SerializeField]
		private Color Ready;

		// Token: 0x040002E2 RID: 738
		[SerializeField]
		[Header("References")]
		private TextMeshPro Text;

		// Token: 0x040002E3 RID: 739
		[SerializeField]
		private Animator Animator;

		// Token: 0x040002E4 RID: 740
		[Header("State")]
		private StartGameTextView.ViewData Data;

		// Token: 0x02000119 RID: 281
		public class UpdateView : IncrementalViewSystemBase<StartGameTextView.ViewData>
		{
			// Token: 0x06000331 RID: 817 RVA: 0x000139E8 File Offset: 0x00011BE8
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireSingletonForUpdate<SLoadoutStatus>();
			}

			// Token: 0x06000332 RID: 818 RVA: 0x000139F8 File Offset: 0x00011BF8
			protected override void OnUpdate()
			{
				StartGameTextView.UpdateView.<>c__DisplayClass1_0 CS$<>8__locals1 = default(StartGameTextView.UpdateView.<>c__DisplayClass1_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.HasSingleton<SLoadoutStatus>())
				{
					return;
				}
				CS$<>8__locals1.state = this._SingletonEntityQuery_SLoadoutStatus_16.GetSingleton<SLoadoutStatus>();
				ForEachLambdaJobDescription entities = base.Entities;
				StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x06000334 RID: 820 RVA: 0x00013AD8 File Offset: 0x00011CD8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = StartGameTextView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SLoadoutStatus_16 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SLoadoutStatus>() });
			}

			// Token: 0x06000335 RID: 821 RVA: 0x00013B40 File Offset: 0x00011D40
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SBeginGameSelector>(),
					ComponentType.ReadOnly<CGroupSelector>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040002E5 RID: 741
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040002E6 RID: 742
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x040002E7 RID: 743
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SLoadoutStatus_16;

			// Token: 0x0200011B RID: 283
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000338 RID: 824 RVA: 0x00013BD8 File Offset: 0x00011DD8
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CGroupSelector selector)
				{
					this.<>4__this.SendUpdate(linked_view, new StartGameTextView.ViewData
					{
						Actions = this.state.Required
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000339 RID: 825 RVA: 0x00013C18 File Offset: 0x00011E18
				public void ReadFromDisplayClass(ref StartGameTextView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.state = displayClass.state;
				}

				// Token: 0x0600033A RID: 826 RVA: 0x00013C32 File Offset: 0x00011E32
				public void WriteToDisplayClass(ref StartGameTextView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.state = this.state;
				}

				// Token: 0x0600033B RID: 827 RVA: 0x00013C4C File Offset: 0x00011E4C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600033C RID: 828 RVA: 0x00013C90 File Offset: 0x00011E90
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_selector.For(i));
					}
				}

				// Token: 0x0600033D RID: 829 RVA: 0x00013D12 File Offset: 0x00011F12
				public void ScheduleTimeInitialize(StartGameTextView.UpdateView componentSystem, ref StartGameTextView.UpdateView.<>c__DisplayClass1_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x0600033E RID: 830 RVA: 0x00013D2C File Offset: 0x00011F2C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040002EA RID: 746
				public StartGameTextView.UpdateView <>4__this;

				// Token: 0x040002EB RID: 747
				public SLoadoutStatus state;

				// Token: 0x040002EC RID: 748
				private StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040002ED RID: 749
				[NativeDisableUnsafePtrRestriction]
				private unsafe StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040002EE RID: 750
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200011C RID: 284
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600033F RID: 831 RVA: 0x00013D4D File Offset: 0x00011F4D
					public void ScheduleTimeInitialize(StartGameTextView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_selector.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000340 RID: 832 RVA: 0x00013D84 File Offset: 0x00011F84
					public StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new StartGameTextView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_selector = this.forParameter_selector.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040002EF RID: 751
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040002F0 RID: 752
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040002F1 RID: 753
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040002F2 RID: 754
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CGroupSelector> forParameter_selector;

					// Token: 0x0200011D RID: 285
					public struct Runtimes
					{
						// Token: 0x040002F3 RID: 755
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040002F4 RID: 756
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040002F5 RID: 757
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040002F6 RID: 758
						public LambdaParameterValueProvider_IComponentData<CGroupSelector>.Runtime runtime_selector;
					}
				}
			}
		}

		// Token: 0x0200011E RID: 286
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<StartGameTextView.ViewData>
		{
			// Token: 0x06000341 RID: 833 RVA: 0x00013DF5 File Offset: 0x00011FF5
			public bool IsChangedFrom(StartGameTextView.ViewData check)
			{
				return this.Actions != check.Actions;
			}

			// Token: 0x06000342 RID: 834 RVA: 0x00013E08 File Offset: 0x00012008
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<StartGameTextView>(false);
			}

			// Token: 0x040002F7 RID: 759
			[Key(0)]
			public SLoadoutStatus.RequiredActions Actions;
		}
	}
}
