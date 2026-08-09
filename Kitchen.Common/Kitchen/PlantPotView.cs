using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020000CA RID: 202
	[Serializable]
	public class PlantPotView : UpdatableObjectView<PlantPotView.ViewData>
	{
		// Token: 0x0600020E RID: 526 RVA: 0x00009244 File Offset: 0x00007444
		protected override void UpdateData(PlantPotView.ViewData data)
		{
			Plant plant;
			if (!GameData.Main.TryGet<Plant>(data.PlantID, out plant, false))
			{
				return;
			}
			PlantStrengthRepresentation representation = plant.GetRepresentation(data.Strength);
			for (int i = 0; i < this.Pots.Count; i++)
			{
				this.Pots[i].SetActive(i == representation - PlantStrengthRepresentation.Default);
			}
		}

		// Token: 0x040001D2 RID: 466
		[SerializeField]
		[Header("References")]
		protected List<GameObject> Pots = new List<GameObject>();

		// Token: 0x020000CB RID: 203
		public class UpdateView : IncrementalViewSystemBase<PlantPotView.ViewData>
		{
			// Token: 0x06000210 RID: 528 RVA: 0x000092BC File Offset: 0x000074BC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				ForEachLambdaJobDescription entities2 = base.Entities;
				PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 <>c__DisplayClass_OnUpdate_LambdaJob2 = default(PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1);
				<>c__DisplayClass_OnUpdate_LambdaJob2.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery2 = this.<>OnUpdate_LambdaJob1_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst2 = PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob1_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(ref <>c__DisplayClass_OnUpdate_LambdaJob2, entityQuery2, s_RunWithoutJobSystemDelegateFieldNoBurst2);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob1_profilerMarker.End();
				}
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000944C File Offset: 0x0000764C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = PlantPotView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this.<>OnUpdate_LambdaJob1_entityQuery = PlantPotView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob1_From(this);
				PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob1_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob1");
			}

			// Token: 0x06000215 RID: 533 RVA: 0x000094BC File Offset: 0x000076BC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CAppliance>(),
					ComponentType.ReadOnly<CPlant>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x06000216 RID: 534 RVA: 0x00009540 File Offset: 0x00007740
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob1_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CCrateAppliance>(),
					ComponentType.ReadOnly<CPlant>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040001D3 RID: 467
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040001D4 RID: 468
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x040001D5 RID: 469
			private EntityQuery <>OnUpdate_LambdaJob1_entityQuery;

			// Token: 0x040001D6 RID: 470
			private ProfilerMarker <>OnUpdate_LambdaJob1_profilerMarker;

			// Token: 0x020000CC RID: 204
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000217 RID: 535 RVA: 0x000095C3 File Offset: 0x000077C3
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView view, [In] ref CAppliance app, [In] ref CPlant plant)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, in view, in app, in plant);
				}

				// Token: 0x06000218 RID: 536 RVA: 0x000095E0 File Offset: 0x000077E0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000219 RID: 537 RVA: 0x00009624 File Offset: 0x00007824
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view.For(i), runtimes.runtime_app.For(i), runtimes.runtime_plant.For(i));
					}
				}

				// Token: 0x0600021A RID: 538 RVA: 0x000096A6 File Offset: 0x000078A6
				public void ScheduleTimeInitialize(PlantPotView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600021B RID: 539 RVA: 0x000096C0 File Offset: 0x000078C0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001D7 RID: 471
				public PlantPotView.UpdateView hostInstance;

				// Token: 0x040001D8 RID: 472
				private PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001D9 RID: 473
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001DA RID: 474
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000CD RID: 205
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600021C RID: 540 RVA: 0x000096E1 File Offset: 0x000078E1
					public void ScheduleTimeInitialize(PlantPotView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_app.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_plant.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600021D RID: 541 RVA: 0x00009718 File Offset: 0x00007918
					public PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_app = this.forParameter_app.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_plant = this.forParameter_plant.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001DB RID: 475
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001DC RID: 476
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040001DD RID: 477
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CAppliance> forParameter_app;

					// Token: 0x040001DE RID: 478
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPlant> forParameter_plant;

					// Token: 0x020000CE RID: 206
					public struct Runtimes
					{
						// Token: 0x040001DF RID: 479
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001E0 RID: 480
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040001E1 RID: 481
						public LambdaParameterValueProvider_IComponentData<CAppliance>.Runtime runtime_app;

						// Token: 0x040001E2 RID: 482
						public LambdaParameterValueProvider_IComponentData<CPlant>.Runtime runtime_plant;
					}
				}
			}

			// Token: 0x020000CF RID: 207
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob1 : IJobChunk
			{
				// Token: 0x0600021E RID: 542 RVA: 0x00009787 File Offset: 0x00007987
				public void OriginalLambdaBody(Entity entity, [In] ref CLinkedView view, [In] ref CCrateAppliance crated, [In] ref CPlant plant)
				{
					this.hostInstance.<OnUpdate>b__0_1(entity, in view, in crated, in plant);
				}

				// Token: 0x0600021F RID: 543 RVA: 0x000097A4 File Offset: 0x000079A4
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000220 RID: 544 RVA: 0x000097E8 File Offset: 0x000079E8
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_view.For(i), runtimes.runtime_crated.For(i), runtimes.runtime_plant.For(i));
					}
				}

				// Token: 0x06000221 RID: 545 RVA: 0x0000986A File Offset: 0x00007A6A
				public void ScheduleTimeInitialize(PlantPotView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000222 RID: 546 RVA: 0x00009884 File Offset: 0x00007A84
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1 ptr = ref UnsafeUtility.AsRef<PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001E3 RID: 483
				public PlantPotView.UpdateView hostInstance;

				// Token: 0x040001E4 RID: 484
				private PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001E5 RID: 485
				[NativeDisableUnsafePtrRestriction]
				private unsafe PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001E6 RID: 486
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000D0 RID: 208
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000223 RID: 547 RVA: 0x000098A5 File Offset: 0x00007AA5
					public void ScheduleTimeInitialize(PlantPotView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_crated.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_plant.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000224 RID: 548 RVA: 0x000098DC File Offset: 0x00007ADC
					public PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new PlantPotView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob1.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_crated = this.forParameter_crated.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_plant = this.forParameter_plant.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001E7 RID: 487
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001E8 RID: 488
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x040001E9 RID: 489
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CCrateAppliance> forParameter_crated;

					// Token: 0x040001EA RID: 490
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPlant> forParameter_plant;

					// Token: 0x020000D1 RID: 209
					public struct Runtimes
					{
						// Token: 0x040001EB RID: 491
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001EC RID: 492
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;

						// Token: 0x040001ED RID: 493
						public LambdaParameterValueProvider_IComponentData<CCrateAppliance>.Runtime runtime_crated;

						// Token: 0x040001EE RID: 494
						public LambdaParameterValueProvider_IComponentData<CPlant>.Runtime runtime_plant;
					}
				}
			}
		}

		// Token: 0x020000D2 RID: 210
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<PlantPotView.ViewData>
		{
			// Token: 0x06000225 RID: 549 RVA: 0x0000994B File Offset: 0x00007B4B
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<PlantPotView>(true);
			}

			// Token: 0x06000226 RID: 550 RVA: 0x00009954 File Offset: 0x00007B54
			public bool IsChangedFrom(PlantPotView.ViewData check)
			{
				return !Mathf.Approximately(this.Strength, check.Strength) || this.PlantID != check.PlantID;
			}

			// Token: 0x040001EF RID: 495
			[Key(1)]
			public float Strength;

			// Token: 0x040001F0 RID: 496
			[Key(2)]
			public int PlantID;
		}
	}
}
