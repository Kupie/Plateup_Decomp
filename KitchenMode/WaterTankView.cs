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
	// Token: 0x02000567 RID: 1383
	[Serializable]
	public class WaterTankView : UpdatableObjectView<WaterTankView.ViewData>
	{
		// Token: 0x06000FD0 RID: 4048 RVA: 0x000438D0 File Offset: 0x00041AD0
		protected override void UpdateData(WaterTankView.ViewData view_data)
		{
			if (this.Water != null)
			{
				this.Water.text = string.Format("{0}/{1}", view_data.Water, GreenhouseHelpers.MaximumWater);
			}
			if (this.WaterObject != null)
			{
				this.WaterObject.gameObject.SetActive(view_data.Water > 0);
				this.WaterObject.localScale = new Vector3(1f, (float)view_data.Water / (float)GreenhouseHelpers.MaximumWater, 1f);
			}
		}

		// Token: 0x04000F1D RID: 3869
		[Header("References")]
		[SerializeField]
		private TextMeshPro Water;

		// Token: 0x04000F1E RID: 3870
		[SerializeField]
		private Transform WaterObject;

		// Token: 0x02000568 RID: 1384
		public class UpdateView : IncrementalViewSystemBase<WaterTankView.ViewData>
		{
			// Token: 0x06000FD2 RID: 4050 RVA: 0x0004396C File Offset: 0x00041B6C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000FD5 RID: 4053 RVA: 0x00043A29 File Offset: 0x00041C29
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = WaterTankView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000FD6 RID: 4054 RVA: 0x00043A60 File Offset: 0x00041C60
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDisplaysWaterLevel>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000F1F RID: 3871
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000F20 RID: 3872
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000569 RID: 1385
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000FD7 RID: 4055 RVA: 0x00043AD3 File Offset: 0x00041CD3
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CDisplaysWaterLevel info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in info);
				}

				// Token: 0x06000FD8 RID: 4056 RVA: 0x00043AF0 File Offset: 0x00041CF0
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000FD9 RID: 4057 RVA: 0x00043B34 File Offset: 0x00041D34
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CDisplaysWaterLevel cdisplaysWaterLevel = runtimes.runtime_info.For(i);
						this.OriginalLambdaBody(entity, num, ref ptr, ref cdisplaysWaterLevel);
					}
				}

				// Token: 0x06000FDA RID: 4058 RVA: 0x00043BBE File Offset: 0x00041DBE
				public void ScheduleTimeInitialize(WaterTankView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x06000FDB RID: 4059 RVA: 0x00043BD8 File Offset: 0x00041DD8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000F21 RID: 3873
				public WaterTankView.UpdateView hostInstance;

				// Token: 0x04000F22 RID: 3874
				private WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000F23 RID: 3875
				[NativeDisableUnsafePtrRestriction]
				private unsafe WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000F24 RID: 3876
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200056A RID: 1386
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000FDC RID: 4060 RVA: 0x00043BF9 File Offset: 0x00041DF9
					public void ScheduleTimeInitialize(WaterTankView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000FDD RID: 4061 RVA: 0x00043C30 File Offset: 0x00041E30
					public WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new WaterTankView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000F25 RID: 3877
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04000F26 RID: 3878
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04000F27 RID: 3879
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04000F28 RID: 3880
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CDisplaysWaterLevel> forParameter_info;

					// Token: 0x0200056B RID: 1387
					public struct Runtimes
					{
						// Token: 0x04000F29 RID: 3881
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04000F2A RID: 3882
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04000F2B RID: 3883
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04000F2C RID: 3884
						public LambdaParameterValueProvider_IComponentData_Tag<CDisplaysWaterLevel>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x0200056C RID: 1388
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<WaterTankView.ViewData>
		{
			// Token: 0x06000FDE RID: 4062 RVA: 0x00043CA1 File Offset: 0x00041EA1
			public bool IsChangedFrom(WaterTankView.ViewData check)
			{
				return this.Water != check.Water;
			}

			// Token: 0x06000FDF RID: 4063 RVA: 0x00043CB4 File Offset: 0x00041EB4
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<WaterTankView>(false);
			}

			// Token: 0x04000F2D RID: 3885
			[Key(0)]
			public int Water;
		}
	}
}
