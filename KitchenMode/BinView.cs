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
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public class BinView : UpdatableObjectView<BinView.ViewData>
	{
		// Token: 0x0600085A RID: 2138 RVA: 0x00022218 File Offset: 0x00020418
		protected override void UpdateData(BinView.ViewData view_data)
		{
			BinView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.Data.Current != data.Current)
			{
				float num = (float)view_data.Current / (float)view_data.Capacity;
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (view_data.Current == view_data.Capacity)
					{
						this.Items[i].SetActive(true);
					}
					else
					{
						this.Items[i].SetActive((float)i < num * (float)(this.Items.Count - 1));
					}
				}
			}
		}

		// Token: 0x0400077E RID: 1918
		[Header("References")]
		[SerializeField]
		private List<GameObject> Items;

		// Token: 0x0400077F RID: 1919
		[Header("State")]
		private BinView.ViewData Data;

		// Token: 0x020002E3 RID: 739
		public class UpdateView : IncrementalViewSystemBase<BinView.ViewData>
		{
			// Token: 0x0600085C RID: 2140 RVA: 0x000222BC File Offset: 0x000204BC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x0600085F RID: 2143 RVA: 0x00022385 File Offset: 0x00020585
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = BinView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000860 RID: 2144 RVA: 0x000223BC File Offset: 0x000205BC
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceBin>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000780 RID: 1920
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000781 RID: 1921
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020002E4 RID: 740
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000861 RID: 2145 RVA: 0x0002242F File Offset: 0x0002062F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CApplianceBin bin)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in bin);
				}

				// Token: 0x06000862 RID: 2146 RVA: 0x0002244C File Offset: 0x0002064C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000863 RID: 2147 RVA: 0x00022490 File Offset: 0x00020690
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_bin.For(i));
					}
				}

				// Token: 0x06000864 RID: 2148 RVA: 0x00022512 File Offset: 0x00020712
				public void ScheduleTimeInitialize(BinView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000865 RID: 2149 RVA: 0x0002252C File Offset: 0x0002072C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000782 RID: 1922
				public BinView.UpdateView hostInstance;

				// Token: 0x04000783 RID: 1923
				private BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000784 RID: 1924
				[NativeDisableUnsafePtrRestriction]
				private unsafe BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000785 RID: 1925
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002E5 RID: 741
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000866 RID: 2150 RVA: 0x0002254D File Offset: 0x0002074D
					public void ScheduleTimeInitialize(BinView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_bin.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000867 RID: 2151 RVA: 0x00022584 File Offset: 0x00020784
					public BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new BinView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_bin = this.forParameter_bin.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000786 RID: 1926
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000787 RID: 1927
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000788 RID: 1928
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000789 RID: 1929
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceBin> forParameter_bin;

					// Token: 0x020002E6 RID: 742
					public struct Runtimes
					{
						// Token: 0x0400078A RID: 1930
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400078B RID: 1931
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400078C RID: 1932
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400078D RID: 1933
						public LambdaParameterValueProvider_IComponentData<CApplianceBin>.Runtime runtime_bin;
					}
				}
			}
		}

		// Token: 0x020002E7 RID: 743
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<BinView.ViewData>
		{
			// Token: 0x06000868 RID: 2152 RVA: 0x000225F5 File Offset: 0x000207F5
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<BinView>(false);
			}

			// Token: 0x06000869 RID: 2153 RVA: 0x000225FE File Offset: 0x000207FE
			public bool IsChangedFrom(BinView.ViewData check)
			{
				return this.Current != check.Current || this.Capacity != check.Capacity;
			}

			// Token: 0x0400078E RID: 1934
			[Key(0)]
			public int Current;

			// Token: 0x0400078F RID: 1935
			[Key(1)]
			public int Capacity;
		}
	}
}
