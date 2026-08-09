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
	// Token: 0x020000D3 RID: 211
	[Serializable]
	public class PlantView : UpdatableObjectView<PlantView.ViewData>
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000997C File Offset: 0x00007B7C
		protected override void UpdateData(PlantView.ViewData data)
		{
			for (int i = 0; i < this.Stages.Count; i++)
			{
				this.Stages[i].SetActive(i == data.Stage);
			}
			if (this.Compost != null)
			{
				this.Compost.SetActive(data.HasCompost);
			}
		}

		// Token: 0x040001F1 RID: 497
		[Header("References")]
		[SerializeField]
		protected GameObject Compost;

		// Token: 0x040001F2 RID: 498
		[SerializeField]
		protected List<GameObject> Stages = new List<GameObject>();

		// Token: 0x020000D4 RID: 212
		public class UpdateView : IncrementalViewSystemBase<PlantView.ViewData>
		{
			// Token: 0x06000229 RID: 553 RVA: 0x000099EC File Offset: 0x00007BEC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600022C RID: 556 RVA: 0x00009AD2 File Offset: 0x00007CD2
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlantView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x0600022D RID: 557 RVA: 0x00009B08 File Offset: 0x00007D08
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCrate>(),
					ComponentType.ReadOnly<CCrateAppliance>(),
					ComponentType.ReadOnly<CPlant>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040001F3 RID: 499
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040001F4 RID: 500
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000D5 RID: 213
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600022E RID: 558 RVA: 0x00009B9B File Offset: 0x00007D9B
				public void OriginalLambdaBody(Entity entity, [In] ref CCrateAppliance app, [In] ref CLinkedView view, [In] ref CPlant plant)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in app, in view, in plant);
				}

				// Token: 0x0600022F RID: 559 RVA: 0x00009BB8 File Offset: 0x00007DB8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000230 RID: 560 RVA: 0x00009BFC File Offset: 0x00007DFC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_app.For(i), runtimes.runtime_view.For(i), runtimes.runtime_plant.For(i));
					}
				}

				// Token: 0x06000231 RID: 561 RVA: 0x00009C7E File Offset: 0x00007E7E
				public void ScheduleTimeInitialize(PlantView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000232 RID: 562 RVA: 0x00009C98 File Offset: 0x00007E98
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001F5 RID: 501
				public PlantView.UpdateView hostInstance;

				// Token: 0x040001F6 RID: 502
				private PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001F7 RID: 503
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001F8 RID: 504
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000D6 RID: 214
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000233 RID: 563 RVA: 0x00009CB9 File Offset: 0x00007EB9
					public void ScheduleTimeInitialize(PlantView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_plant.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000234 RID: 564 RVA: 0x00009CF0 File Offset: 0x00007EF0
					public PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlantView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_plant = this.forParameter_plant.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001F9 RID: 505
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001FA RID: 506
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCrateAppliance> forParameter_app;

					// Token: 0x040001FB RID: 507
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040001FC RID: 508
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPlant> forParameter_plant;

					// Token: 0x020000D7 RID: 215
					public struct Runtimes
					{
						// Token: 0x040001FD RID: 509
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001FE RID: 510
						public LambdaParameterValueProvider_IComponentData<CCrateAppliance>.Runtime runtime_app;

						// Token: 0x040001FF RID: 511
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x04000200 RID: 512
						public LambdaParameterValueProvider_IComponentData<CPlant>.Runtime runtime_plant;
					}
				}
			}
		}

		// Token: 0x020000D8 RID: 216
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlantView.ViewData>
		{
			// Token: 0x06000235 RID: 565 RVA: 0x00009D5F File Offset: 0x00007F5F
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlantView>(false);
			}

			// Token: 0x06000236 RID: 566 RVA: 0x00009D68 File Offset: 0x00007F68
			public bool IsChangedFrom(PlantView.ViewData check)
			{
				return this.Plant != check.Plant || this.Stage != check.Stage || this.HasCompost != check.HasCompost;
			}

			// Token: 0x04000201 RID: 513
			[Key(0)]
			public int Plant;

			// Token: 0x04000202 RID: 514
			[Key(1)]
			public int Stage;

			// Token: 0x04000203 RID: 515
			[Key(2)]
			public bool HasCompost;
		}
	}
}
