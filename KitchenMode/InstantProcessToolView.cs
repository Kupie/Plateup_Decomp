using System;
using System.Runtime.InteropServices;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.VFX;

namespace Kitchen
{
	// Token: 0x02000669 RID: 1641
	public class InstantProcessToolView : UpdatableObjectView<InstantProcessToolView.ViewData>
	{
		// Token: 0x060012D9 RID: 4825 RVA: 0x000514DC File Offset: 0x0004F6DC
		protected override void UpdateData(InstantProcessToolView.ViewData view_data)
		{
			if (this.OffCooldown)
			{
				this.OffCooldown.SetActive(!view_data.OnCooldown);
			}
			if (this.OnCooldown)
			{
				this.OnCooldown.SetActive(view_data.OnCooldown);
			}
			if (this.VFX && !this.IsOnCooldown && view_data.OnCooldown)
			{
				this.VFX.SendEvent(this.VFXBurstEvent);
			}
			this.IsOnCooldown = view_data.OnCooldown;
		}

		// Token: 0x0400128C RID: 4748
		[SerializeField]
		[Header("Configuration")]
		private string VFXBurstEvent;

		// Token: 0x0400128D RID: 4749
		[Header("State")]
		private bool IsOnCooldown;

		// Token: 0x0400128E RID: 4750
		[SerializeField]
		[Header("References")]
		private GameObject OffCooldown;

		// Token: 0x0400128F RID: 4751
		[SerializeField]
		private GameObject OnCooldown;

		// Token: 0x04001290 RID: 4752
		[SerializeField]
		private VisualEffect VFX;

		// Token: 0x0200066A RID: 1642
		public class UpdateView : IncrementalViewSystemBase<InstantProcessToolView.ViewData>
		{
			// Token: 0x060012DB RID: 4827 RVA: 0x0005156C File Offset: 0x0004F76C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060012DE RID: 4830 RVA: 0x00051627 File Offset: 0x0004F827
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = InstantProcessToolView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060012DF RID: 4831 RVA: 0x0005165C File Offset: 0x0004F85C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CInstantProcessTool>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04001291 RID: 4753
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04001292 RID: 4754
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200066B RID: 1643
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060012E0 RID: 4832 RVA: 0x000516CF File Offset: 0x0004F8CF
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CInstantProcessTool tool)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in tool);
				}

				// Token: 0x060012E1 RID: 4833 RVA: 0x000516EC File Offset: 0x0004F8EC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060012E2 RID: 4834 RVA: 0x00051730 File Offset: 0x0004F930
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_tool.For(i));
					}
				}

				// Token: 0x060012E3 RID: 4835 RVA: 0x000517B2 File Offset: 0x0004F9B2
				public void ScheduleTimeInitialize(InstantProcessToolView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060012E4 RID: 4836 RVA: 0x000517CC File Offset: 0x0004F9CC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04001293 RID: 4755
				public InstantProcessToolView.UpdateView hostInstance;

				// Token: 0x04001294 RID: 4756
				private InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04001295 RID: 4757
				[NativeDisableUnsafePtrRestriction]
				private unsafe InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001296 RID: 4758
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200066C RID: 1644
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060012E5 RID: 4837 RVA: 0x000517ED File Offset: 0x0004F9ED
					public void ScheduleTimeInitialize(InstantProcessToolView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_tool.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060012E6 RID: 4838 RVA: 0x00051824 File Offset: 0x0004FA24
					public InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new InstantProcessToolView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_tool = this.forParameter_tool.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04001297 RID: 4759
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04001298 RID: 4760
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04001299 RID: 4761
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x0400129A RID: 4762
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CInstantProcessTool> forParameter_tool;

					// Token: 0x0200066D RID: 1645
					public struct Runtimes
					{
						// Token: 0x0400129B RID: 4763
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400129C RID: 4764
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400129D RID: 4765
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400129E RID: 4766
						public LambdaParameterValueProvider_IComponentData<CInstantProcessTool>.Runtime runtime_tool;
					}
				}
			}
		}

		// Token: 0x0200066E RID: 1646
		[MessagePackObject(false)]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<InstantProcessToolView.ViewData>
		{
			// Token: 0x060012E7 RID: 4839 RVA: 0x00051895 File Offset: 0x0004FA95
			public bool IsChangedFrom(InstantProcessToolView.ViewData check)
			{
				return this.OnCooldown != check.OnCooldown;
			}

			// Token: 0x060012E8 RID: 4840 RVA: 0x000518A8 File Offset: 0x0004FAA8
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<InstantProcessToolView>(false);
			}

			// Token: 0x0400129F RID: 4767
			[Key(1)]
			public bool OnCooldown;
		}
	}
}
