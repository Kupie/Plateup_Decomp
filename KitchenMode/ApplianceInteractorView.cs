using System;
using System.Runtime.InteropServices;
using Kitchen.Components;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200029B RID: 667
	public class ApplianceInteractorView : UpdatableObjectView<ApplianceInteractorView.ViewData>
	{
		// Token: 0x0600074F RID: 1871 RVA: 0x0001EB5E File Offset: 0x0001CD5E
		protected override void UpdateData(ApplianceInteractorView.ViewData view_data)
		{
			if (this.Animator == null)
			{
				return;
			}
			this.Animator.SetBool(ApplianceInteractorView.IsInteracting, view_data.IsInteracting);
		}

		// Token: 0x04000696 RID: 1686
		[Header("References")]
		[SerializeField]
		private Animator Animator;

		// Token: 0x04000697 RID: 1687
		[Header("State")]
		private SoundSource Sound;

		// Token: 0x04000698 RID: 1688
		private static readonly int IsInteracting = Animator.StringToHash("IsInteracting");

		// Token: 0x0200029C RID: 668
		public class UpdateView : IncrementalViewSystemBase<ApplianceInteractorView.ViewData>
		{
			// Token: 0x06000752 RID: 1874 RVA: 0x0001EBA0 File Offset: 0x0001CDA0
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000755 RID: 1877 RVA: 0x0001EC85 File Offset: 0x0001CE85
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ApplianceInteractorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x0001ECBC File Offset: 0x0001CEBC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAutomatedInteractor>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000699 RID: 1689
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400069A RID: 1690
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200029D RID: 669
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000757 RID: 1879 RVA: 0x0001ED2F File Offset: 0x0001CF2F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CAutomatedInteractor automated_interactor)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in automated_interactor);
				}

				// Token: 0x06000758 RID: 1880 RVA: 0x0001ED4C File Offset: 0x0001CF4C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000759 RID: 1881 RVA: 0x0001ED90 File Offset: 0x0001CF90
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_automated_interactor.For(i));
					}
				}

				// Token: 0x0600075A RID: 1882 RVA: 0x0001EE12 File Offset: 0x0001D012
				public void ScheduleTimeInitialize(ApplianceInteractorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600075B RID: 1883 RVA: 0x0001EE2C File Offset: 0x0001D02C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400069B RID: 1691
				public ApplianceInteractorView.UpdateView hostInstance;

				// Token: 0x0400069C RID: 1692
				private ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400069D RID: 1693
				[NativeDisableUnsafePtrRestriction]
				private unsafe ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400069E RID: 1694
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200029E RID: 670
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600075C RID: 1884 RVA: 0x0001EE4D File Offset: 0x0001D04D
					public void ScheduleTimeInitialize(ApplianceInteractorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_automated_interactor.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600075D RID: 1885 RVA: 0x0001EE84 File Offset: 0x0001D084
					public ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ApplianceInteractorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_automated_interactor = this.forParameter_automated_interactor.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400069F RID: 1695
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040006A0 RID: 1696
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040006A1 RID: 1697
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040006A2 RID: 1698
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAutomatedInteractor> forParameter_automated_interactor;

					// Token: 0x0200029F RID: 671
					public struct Runtimes
					{
						// Token: 0x040006A3 RID: 1699
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040006A4 RID: 1700
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040006A5 RID: 1701
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040006A6 RID: 1702
						public LambdaParameterValueProvider_IComponentData<CAutomatedInteractor>.Runtime runtime_automated_interactor;
					}
				}
			}
		}

		// Token: 0x020002A0 RID: 672
		[MessagePackObject(false)]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<ApplianceInteractorView.ViewData>
		{
			// Token: 0x0600075E RID: 1886 RVA: 0x0001EEF5 File Offset: 0x0001D0F5
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<ApplianceInteractorView>(false);
			}

			// Token: 0x0600075F RID: 1887 RVA: 0x0001EEFE File Offset: 0x0001D0FE
			public bool IsChangedFrom(ApplianceInteractorView.ViewData check)
			{
				return this.Process != check.Process || this.IsInteracting != check.IsInteracting;
			}

			// Token: 0x040006A7 RID: 1703
			[Key(0)]
			public int Process;

			// Token: 0x040006A8 RID: 1704
			[Key(1)]
			public bool IsInteracting;
		}
	}
}
