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
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class FixedDishView : UpdatableObjectView<FixedDishView.ViewData>
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x0000CFFC File Offset: 0x0000B1FC
		protected override void UpdateData(FixedDishView.ViewData data)
		{
			TextMeshPro label = this.Label;
			string text;
			switch (data.Reason)
			{
			case FixedDishReason.Franchise:
				text = base.Localisation["PLAN_LABEL_DISH_FRANCHISE"];
				break;
			case FixedDishReason.Speedrun:
				text = base.Localisation["STATS_SPEEDRUN"];
				break;
			case FixedDishReason.Setting:
				text = base.Localisation["PLAN_LABEL_FLOORPLAN"];
				break;
			default:
				text = "";
				break;
			}
			label.text = text;
		}

		// Token: 0x040001C3 RID: 451
		[Header("References")]
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x020000B7 RID: 183
		public class UpdateView : IncrementalViewSystemBase<FixedDishView.ViewData>
		{
			// Token: 0x060001F8 RID: 504 RVA: 0x0000D07C File Offset: 0x0000B27C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060001FB RID: 507 RVA: 0x0000D15B File Offset: 0x0000B35B
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = FixedDishView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060001FC RID: 508 RVA: 0x0000D190 File Offset: 0x0000B390
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<SFixedDishPedestal>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040001C4 RID: 452
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040001C5 RID: 453
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020000B8 RID: 184
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060001FD RID: 509 RVA: 0x0000D203 File Offset: 0x0000B403
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in view);
				}

				// Token: 0x060001FE RID: 510 RVA: 0x0000D21C File Offset: 0x0000B41C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060001FF RID: 511 RVA: 0x0000D260 File Offset: 0x0000B460
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x06000200 RID: 512 RVA: 0x0000D2D3 File Offset: 0x0000B4D3
				public void ScheduleTimeInitialize(FixedDishView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000201 RID: 513 RVA: 0x0000D2EC File Offset: 0x0000B4EC
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040001C6 RID: 454
				public FixedDishView.UpdateView hostInstance;

				// Token: 0x040001C7 RID: 455
				private FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040001C8 RID: 456
				[NativeDisableUnsafePtrRestriction]
				private unsafe FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040001C9 RID: 457
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020000B9 RID: 185
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000202 RID: 514 RVA: 0x0000D30D File Offset: 0x0000B50D
					public void ScheduleTimeInitialize(FixedDishView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000203 RID: 515 RVA: 0x0000D338 File Offset: 0x0000B538
					public FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new FixedDishView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040001CA RID: 458
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040001CB RID: 459
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040001CC RID: 460
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x020000BA RID: 186
					public struct Runtimes
					{
						// Token: 0x040001CD RID: 461
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040001CE RID: 462
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040001CF RID: 463
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x020000BB RID: 187
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<FixedDishView.ViewData>
		{
			// Token: 0x06000204 RID: 516 RVA: 0x0000D394 File Offset: 0x0000B594
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<FixedDishView>(false);
			}

			// Token: 0x06000205 RID: 517 RVA: 0x0000D39D File Offset: 0x0000B59D
			public bool IsChangedFrom(FixedDishView.ViewData check)
			{
				return this.Reason != check.Reason;
			}

			// Token: 0x040001D0 RID: 464
			[Key(0)]
			public FixedDishReason Reason;
		}
	}
}
