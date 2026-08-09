using System;
using System.Runtime.InteropServices;
using KitchenData;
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
	// Token: 0x02000151 RID: 337
	[Serializable]
	public class DishChoiceView : UpdatableObjectView<DishChoiceView.ViewData>
	{
		// Token: 0x060003CD RID: 973 RVA: 0x000167F8 File Offset: 0x000149F8
		protected override void UpdateData(DishChoiceView.ViewData data)
		{
			DishChoiceView.ViewData data2 = this.Data;
			this.Data = data;
			Dish dish;
			if (data.Dish != 0 && GameData.Main.TryGet<Dish>(data.Dish, out dish, true))
			{
				if (this.Label != null)
				{
					this.Label.text = dish.Name;
				}
				if (this.Renderer != null && dish.IconPrefab != null)
				{
					base.RegisterDisposable<Material>(this.Renderer.material).SetTexture(DishChoiceView.Image, PrefabSnapshot.GetSnapshot(dish.IconPrefab, false));
				}
			}
		}

		// Token: 0x04000396 RID: 918
		[Header("References")]
		[SerializeField]
		private TextMeshPro Label;

		// Token: 0x04000397 RID: 919
		[SerializeField]
		private MeshRenderer Renderer;

		// Token: 0x04000398 RID: 920
		[Header("State")]
		private DishChoiceView.ViewData Data;

		// Token: 0x04000399 RID: 921
		private static readonly int Image = Shader.PropertyToID("_Image");

		// Token: 0x02000152 RID: 338
		public class UpdateView : IncrementalViewSystemBase<DishChoiceView.ViewData>
		{
			// Token: 0x060003D0 RID: 976 RVA: 0x000168AC File Offset: 0x00014AAC
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060003D3 RID: 979 RVA: 0x00016967 File Offset: 0x00014B67
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = DishChoiceView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060003D4 RID: 980 RVA: 0x0001699C File Offset: 0x00014B9C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDishChoice>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400039A RID: 922
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400039B RID: 923
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x02000153 RID: 339
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060003D5 RID: 981 RVA: 0x00016A0F File Offset: 0x00014C0F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked, [In] ref CDishChoice choice)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked, in choice);
				}

				// Token: 0x060003D6 RID: 982 RVA: 0x00016A2C File Offset: 0x00014C2C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060003D7 RID: 983 RVA: 0x00016A70 File Offset: 0x00014C70
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked.For(i), runtimes.runtime_choice.For(i));
					}
				}

				// Token: 0x060003D8 RID: 984 RVA: 0x00016AF2 File Offset: 0x00014CF2
				public void ScheduleTimeInitialize(DishChoiceView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060003D9 RID: 985 RVA: 0x00016B0C File Offset: 0x00014D0C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400039C RID: 924
				public DishChoiceView.UpdateView hostInstance;

				// Token: 0x0400039D RID: 925
				private DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400039E RID: 926
				[NativeDisableUnsafePtrRestriction]
				private unsafe DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400039F RID: 927
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x02000154 RID: 340
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060003DA RID: 986 RVA: 0x00016B2D File Offset: 0x00014D2D
					public void ScheduleTimeInitialize(DishChoiceView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_choice.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060003DB RID: 987 RVA: 0x00016B64 File Offset: 0x00014D64
					public DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DishChoiceView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked = this.forParameter_linked.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_choice = this.forParameter_choice.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040003A0 RID: 928
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040003A1 RID: 929
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040003A2 RID: 930
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked;

					// Token: 0x040003A3 RID: 931
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDishChoice> forParameter_choice;

					// Token: 0x02000155 RID: 341
					public struct Runtimes
					{
						// Token: 0x040003A4 RID: 932
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040003A5 RID: 933
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040003A6 RID: 934
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked;

						// Token: 0x040003A7 RID: 935
						public LambdaParameterValueProvider_IComponentData<CDishChoice>.Runtime runtime_choice;
					}
				}
			}
		}

		// Token: 0x02000156 RID: 342
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<DishChoiceView.ViewData>
		{
			// Token: 0x060003DC RID: 988 RVA: 0x00016BD5 File Offset: 0x00014DD5
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<DishChoiceView>(false);
			}

			// Token: 0x060003DD RID: 989 RVA: 0x00016BDE File Offset: 0x00014DDE
			public bool IsChangedFrom(DishChoiceView.ViewData check)
			{
				return this.Dish != check.Dish;
			}

			// Token: 0x040003A8 RID: 936
			[Key(0)]
			public int Dish;
		}
	}
}
