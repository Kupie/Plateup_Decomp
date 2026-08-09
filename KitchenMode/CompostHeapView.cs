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
	// Token: 0x02000541 RID: 1345
	[Serializable]
	public class CompostHeapView : UpdatableObjectView<CompostHeapView.ViewData>
	{
		// Token: 0x06000F61 RID: 3937 RVA: 0x00041A54 File Offset: 0x0003FC54
		protected override void UpdateData(CompostHeapView.ViewData view_data)
		{
			if (this.Compost != null)
			{
				this.Compost.text = string.Format("{0}/{1}", view_data.Compost, GreenhouseHelpers.MaximumCompost);
			}
			if (this.CompostObject != null)
			{
				this.CompostObject.gameObject.SetActive(view_data.Compost > 0);
				this.CompostObject.localScale = new Vector3(1f, (float)view_data.Compost / (float)GreenhouseHelpers.MaximumCompost, 1f);
			}
		}

		// Token: 0x04000EA9 RID: 3753
		[Header("References")]
		[SerializeField]
		private TextMeshPro Compost;

		// Token: 0x04000EAA RID: 3754
		[SerializeField]
		private Transform CompostObject;

		// Token: 0x02000542 RID: 1346
		public class UpdateView : IncrementalViewSystemBase<CompostHeapView.ViewData>
		{
			// Token: 0x06000F63 RID: 3939 RVA: 0x00041AF0 File Offset: 0x0003FCF0
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000F66 RID: 3942 RVA: 0x00041BAD File Offset: 0x0003FDAD
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CompostHeapView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000F67 RID: 3943 RVA: 0x00041BE4 File Offset: 0x0003FDE4
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDisplaysCompostLevel>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000EAB RID: 3755
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000EAC RID: 3756
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000543 RID: 1347
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000F68 RID: 3944 RVA: 0x00041C57 File Offset: 0x0003FE57
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CDisplaysCompostLevel info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in info);
				}

				// Token: 0x06000F69 RID: 3945 RVA: 0x00041C74 File Offset: 0x0003FE74
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000F6A RID: 3946 RVA: 0x00041CB8 File Offset: 0x0003FEB8
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CDisplaysCompostLevel cdisplaysCompostLevel = runtimes.runtime_info.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref cdisplaysCompostLevel);
					}
				}

				// Token: 0x06000F6B RID: 3947 RVA: 0x00041D42 File Offset: 0x0003FF42
				public void ScheduleTimeInitialize(CompostHeapView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000F6C RID: 3948 RVA: 0x00041D5C File Offset: 0x0003FF5C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000EAD RID: 3757
				public CompostHeapView.UpdateView hostInstance;

				// Token: 0x04000EAE RID: 3758
				private CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000EAF RID: 3759
				[NativeDisableUnsafePtrRestriction]
				private unsafe CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000EB0 RID: 3760
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000544 RID: 1348
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000F6D RID: 3949 RVA: 0x00041D7D File Offset: 0x0003FF7D
					public void ScheduleTimeInitialize(CompostHeapView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000F6E RID: 3950 RVA: 0x00041DB4 File Offset: 0x0003FFB4
					public CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CompostHeapView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000EB1 RID: 3761
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000EB2 RID: 3762
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000EB3 RID: 3763
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000EB4 RID: 3764
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CDisplaysCompostLevel> forParameter_info;

					// Token: 0x02000545 RID: 1349
					public struct Runtimes
					{
						// Token: 0x04000EB5 RID: 3765
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000EB6 RID: 3766
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000EB7 RID: 3767
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000EB8 RID: 3768
						public LambdaParameterValueProvider_IComponentData_Tag<CDisplaysCompostLevel>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x02000546 RID: 1350
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CompostHeapView.ViewData>
		{
			// Token: 0x06000F6F RID: 3951 RVA: 0x00041E25 File Offset: 0x00040025
			public bool IsChangedFrom(CompostHeapView.ViewData check)
			{
				return this.Compost != check.Compost;
			}

			// Token: 0x06000F70 RID: 3952 RVA: 0x00041E38 File Offset: 0x00040038
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CompostHeapView>(false);
			}

			// Token: 0x04000EB9 RID: 3769
			[Key(0)]
			public int Compost;
		}
	}
}
