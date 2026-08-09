using System;
using System.Collections.Generic;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200068F RID: 1679
	public class IllusionWallView : UpdatableObjectView<IllusionWallView.ViewData>
	{
		// Token: 0x06001303 RID: 4867 RVA: 0x00051DD3 File Offset: 0x0004FFD3
		protected override void UpdateData(IllusionWallView.ViewData view_data)
		{
			if (this.LayoutView != null && this.LayoutView.Builder != null)
			{
				this.LayoutView.Builder.SetIllusionWalls(view_data.IllusionWalls);
			}
		}

		// Token: 0x040012D1 RID: 4817
		[Header("References")]
		[SerializeField]
		private LayoutView LayoutView;

		// Token: 0x02000690 RID: 1680
		public class UpdateView : IncrementalViewSystemBase<IllusionWallView.ViewData>
		{
			// Token: 0x06001305 RID: 4869 RVA: 0x00051E10 File Offset: 0x00050010
			protected override void Initialise()
			{
				base.Initialise();
				this.Appliances = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[]
				{
					typeof(CAppliance),
					typeof(CApplianceIllusionWall),
					typeof(CPosition)
				}).None(new ComponentType[]
				{
					typeof(CApplianceGhost),
					typeof(CApplianceChair),
					typeof(CDoesNotOccupy),
					typeof(CShopEntity)
				}) });
			}

			// Token: 0x06001306 RID: 4870 RVA: 0x00051EF4 File Offset: 0x000500F4
			protected override void OnUpdate()
			{
				IllusionWallView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(IllusionWallView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.Has<SLayout>())
				{
					return;
				}
				using (NativeArray<CPosition> nativeArray = this.Appliances.ToComponentDataArray<CPosition>(Allocator.Temp))
				{
					CS$<>8__locals1.illusion_walls = new List<ValueTuple<Vector3, Vector3>>(nativeArray.Length);
					foreach (CPosition cposition in nativeArray)
					{
						CS$<>8__locals1.illusion_walls.Add(new ValueTuple<Vector3, Vector3>(cposition.Position.Rounded(), cposition.ForwardPosition.Rounded()));
					}
					ForEachLambdaJobDescription entities = base.Entities;
					IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
			}

			// Token: 0x06001308 RID: 4872 RVA: 0x00052078 File Offset: 0x00050278
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = IllusionWallView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06001309 RID: 4873 RVA: 0x000520B0 File Offset: 0x000502B0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadWrite<CLinkedView>(),
					ComponentType.ReadOnly<CLayoutView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x040012D2 RID: 4818
			private EntityQuery Appliances;

			// Token: 0x040012D3 RID: 4819
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x040012D4 RID: 4820
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000692 RID: 1682
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600130C RID: 4876 RVA: 0x00052138 File Offset: 0x00050338
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, ref CLinkedView linked_view, in CLayoutView layout)
				{
					this.<>4__this.SendUpdate(linked_view, new IllusionWallView.ViewData
					{
						IllusionWalls = this.illusion_walls
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x0600130D RID: 4877 RVA: 0x00052173 File Offset: 0x00050373
				public void ReadFromDisplayClass(ref IllusionWallView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.illusion_walls = displayClass.illusion_walls;
				}

				// Token: 0x0600130E RID: 4878 RVA: 0x0005218D File Offset: 0x0005038D
				public void WriteToDisplayClass(ref IllusionWallView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.illusion_walls = this.illusion_walls;
				}

				// Token: 0x0600130F RID: 4879 RVA: 0x000521A8 File Offset: 0x000503A8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06001310 RID: 4880 RVA: 0x000521EC File Offset: 0x000503EC
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_layout.For(i));
					}
				}

				// Token: 0x06001311 RID: 4881 RVA: 0x0005226E File Offset: 0x0005046E
				public void ScheduleTimeInitialize(IllusionWallView.UpdateView componentSystem, ref IllusionWallView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06001312 RID: 4882 RVA: 0x00052288 File Offset: 0x00050488
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040012D7 RID: 4823
				public IllusionWallView.UpdateView <>4__this;

				// Token: 0x040012D8 RID: 4824
				public List<ValueTuple<Vector3, Vector3>> illusion_walls;

				// Token: 0x040012D9 RID: 4825
				private IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040012DA RID: 4826
				[NativeDisableUnsafePtrRestriction]
				private unsafe IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040012DB RID: 4827
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000693 RID: 1683
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001313 RID: 4883 RVA: 0x000522A9 File Offset: 0x000504A9
					public void ScheduleTimeInitialize(IllusionWallView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, false);
						this.forParameter_layout.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001314 RID: 4884 RVA: 0x000522E0 File Offset: 0x000504E0
					public IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new IllusionWallView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_layout = this.forParameter_layout.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040012DC RID: 4828
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040012DD RID: 4829
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040012DE RID: 4830
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040012DF RID: 4831
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLayoutView> forParameter_layout;

					// Token: 0x02000694 RID: 1684
					public struct Runtimes
					{
						// Token: 0x040012E0 RID: 4832
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040012E1 RID: 4833
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040012E2 RID: 4834
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040012E3 RID: 4835
						public LambdaParameterValueProvider_IComponentData<CLayoutView>.Runtime runtime_layout;
					}
				}
			}
		}

		// Token: 0x02000695 RID: 1685
		[MessagePackObject(false)]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<IllusionWallView.ViewData>
		{
			// Token: 0x06001315 RID: 4885 RVA: 0x00052351 File Offset: 0x00050551
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<IllusionWallView>(false);
			}

			// Token: 0x06001316 RID: 4886 RVA: 0x0005235A File Offset: 0x0005055A
			public bool IsChangedFrom(IllusionWallView.ViewData check)
			{
				return !this.IllusionWalls.IsEqual(check.IllusionWalls);
			}

			// Token: 0x040012E4 RID: 4836
			[Key(0)]
			public List<ValueTuple<Vector3, Vector3>> IllusionWalls;
		}
	}
}
