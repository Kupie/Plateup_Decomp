using System;
using System.Runtime.InteropServices;
using KitchenData;
using MessagePack;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;

namespace Kitchen
{
	// Token: 0x02000019 RID: 25
	[Serializable]
	public class HeatIncreaseView : UpdatableObjectView<HeatIncreaseView.ViewData>
	{
		// Token: 0x06000043 RID: 67 RVA: 0x000046EC File Offset: 0x000028EC
		protected override void UpdateData(HeatIncreaseView.ViewData data)
		{
			ICard card = null;
			Dish dish;
			if (GameData.Main.TryGet<Dish>(data.Dish, out dish, false) && data.HasHeat)
			{
				card = GameData.Main.GetHeatCard(dish, data.NewHeatLevel);
			}
			if (card == null)
			{
				this.HeatCard.SetVisible(false);
				return;
			}
			this.HeatCard.SetUnlock(card);
			this.HeatCard.SetVisible(true);
		}

		// Token: 0x04000030 RID: 48
		public UnlockCardElement HeatCard;

		// Token: 0x0200001A RID: 26
		public class UpdateView : IncrementalViewSystemBase<HeatIncreaseView.ViewData>
		{
			// Token: 0x06000045 RID: 69 RVA: 0x0000475C File Offset: 0x0000295C
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00004834 File Offset: 0x00002A34
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = HeatIncreaseView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x06000049 RID: 73 RVA: 0x0000486C File Offset: 0x00002A6C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CNewsHeat>(),
					ComponentType.ReadOnly<CLinkedView>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04000031 RID: 49
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04000032 RID: 50
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0200001B RID: 27
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x0600004A RID: 74 RVA: 0x000048DF File Offset: 0x00002ADF
				public void OriginalLambdaBody(Entity e, [In] ref CNewsHeat heat, [In] ref CLinkedView view)
				{
					this.hostInstance.<OnUpdate>b__0_0(e, in heat, in view);
				}

				// Token: 0x0600004B RID: 75 RVA: 0x000048F8 File Offset: 0x00002AF8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x0600004C RID: 76 RVA: 0x0000493C File Offset: 0x00002B3C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_e.For(i), runtimes.runtime_heat.For(i), runtimes.runtime_view.For(i));
					}
				}

				// Token: 0x0600004D RID: 77 RVA: 0x000049AF File Offset: 0x00002BAF
				public void ScheduleTimeInitialize(HeatIncreaseView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x0600004E RID: 78 RVA: 0x000049C8 File Offset: 0x00002BC8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04000033 RID: 51
				public HeatIncreaseView.UpdateView hostInstance;

				// Token: 0x04000034 RID: 52
				private HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04000035 RID: 53
				[NativeDisableUnsafePtrRestriction]
				private unsafe HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04000036 RID: 54
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200001C RID: 28
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600004F RID: 79 RVA: 0x000049E9 File Offset: 0x00002BE9
					public void ScheduleTimeInitialize(HeatIncreaseView.UpdateView componentSystem)
					{
						this.forParameter_e.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_heat.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_view.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000050 RID: 80 RVA: 0x00004A14 File Offset: 0x00002C14
					public HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new HeatIncreaseView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_e = this.forParameter_e.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_heat = this.forParameter_heat.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_view = this.forParameter_view.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04000037 RID: 55
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_e;

					// Token: 0x04000038 RID: 56
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CNewsHeat> forParameter_heat;

					// Token: 0x04000039 RID: 57
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_view;

					// Token: 0x0200001D RID: 29
					public struct Runtimes
					{
						// Token: 0x0400003A RID: 58
						public LambdaParameterValueProvider_Entity.Runtime runtime_e;

						// Token: 0x0400003B RID: 59
						public LambdaParameterValueProvider_IComponentData<CNewsHeat>.Runtime runtime_heat;

						// Token: 0x0400003C RID: 60
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_view;
					}
				}
			}
		}

		// Token: 0x0200001E RID: 30
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData.ICheckForChanges<HeatIncreaseView.ViewData>, ISpecificViewData, IViewData, IViewResponseData
		{
			// Token: 0x06000051 RID: 81 RVA: 0x00004A6E File Offset: 0x00002C6E
			public bool IsChangedFrom(HeatIncreaseView.ViewData check)
			{
				return this.NewHeatLevel != check.NewHeatLevel || this.Dish != check.Dish;
			}

			// Token: 0x06000052 RID: 82 RVA: 0x00004A91 File Offset: 0x00002C91
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<HeatIncreaseView>(false);
			}

			// Token: 0x0400003D RID: 61
			[Key(0)]
			public int NewHeatLevel;

			// Token: 0x0400003E RID: 62
			[Key(1)]
			public int Dish;

			// Token: 0x0400003F RID: 63
			[Key(2)]
			public bool HasHeat;
		}
	}
}
