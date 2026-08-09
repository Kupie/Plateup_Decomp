using System;
using System.Runtime.InteropServices;
using System.Text;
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
	// Token: 0x020005C7 RID: 1479
	[Serializable]
	public class DishIndicatorView : UpdatableObjectView<DishIndicatorView.ViewData>
	{
		// Token: 0x060010CB RID: 4299 RVA: 0x000476FC File Offset: 0x000458FC
		protected override void UpdateData(DishIndicatorView.ViewData view_data)
		{
			Dish dish;
			if (GameData.Main.TryGet<Dish>(view_data.Dish, out dish, false))
			{
				this.Title.text = dish.Name;
				this.Difficulty.text = this.GetInfoIconString("INFO_RECIPE_DIFFICULTY", "star", dish.RecipeDifficulty());
				return;
			}
			this.Title.text = "?";
			this.Difficulty.text = "";
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00047774 File Offset: 0x00045974
		private string GetInfoIconString(string type, string icon, int count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<nobr>");
			stringBuilder.Append(GameData.Main.GlobalLocalisation[type]);
			stringBuilder.Append(" <cspace=0.2em>");
			for (int i = 0; i < 5; i++)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"<sprite name=\"",
					icon,
					"\" ",
					(count <= i) ? "color=#000000" : "",
					">"
				}));
			}
			stringBuilder.Append("</cspace></nobr>");
			return stringBuilder.ToString();
		}

		// Token: 0x04001035 RID: 4149
		[Header("References")]
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x04001036 RID: 4150
		[SerializeField]
		private TextMeshPro Difficulty;

		// Token: 0x020005C8 RID: 1480
		public class UpdateView : IncrementalViewSystemBase<DishIndicatorView.ViewData>
		{
			// Token: 0x060010CE RID: 4302 RVA: 0x00047820 File Offset: 0x00045A20
			protected override void OnUpdate()
			{
				ForEachLambdaJobDescription entities = base.Entities;
				DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
			}

			// Token: 0x060010D1 RID: 4305 RVA: 0x000478D7 File Offset: 0x00045AD7
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = DishIndicatorView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060010D2 RID: 4306 RVA: 0x0004790C File Offset: 0x00045B0C
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CDishInfo>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04001037 RID: 4151
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04001038 RID: 4152
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005C9 RID: 1481
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060010D3 RID: 4307 RVA: 0x0004797F File Offset: 0x00045B7F
				public void OriginalLambdaBody(Entity entity, int entityInQueryIndex, [In] ref CLinkedView linked_view, [In] ref CDishInfo info)
				{
					this.hostInstance.<OnUpdate>b__0_0(entity, entityInQueryIndex, in linked_view, in info);
				}

				// Token: 0x060010D4 RID: 4308 RVA: 0x0004799C File Offset: 0x00045B9C
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060010D5 RID: 4309 RVA: 0x000479E0 File Offset: 0x00045BE0
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_info.For(i));
					}
				}

				// Token: 0x060010D6 RID: 4310 RVA: 0x00047A62 File Offset: 0x00045C62
				public void ScheduleTimeInitialize(DishIndicatorView.UpdateView componentSystem)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.hostInstance = componentSystem;
				}

				// Token: 0x060010D7 RID: 4311 RVA: 0x00047A7C File Offset: 0x00045C7C
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x04001039 RID: 4153
				public DishIndicatorView.UpdateView hostInstance;

				// Token: 0x0400103A RID: 4154
				private DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x0400103B RID: 4155
				[NativeDisableUnsafePtrRestriction]
				private unsafe DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x0400103C RID: 4156
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005CA RID: 1482
				private struct LambdaParameterValueProviders
				{
					// Token: 0x060010D8 RID: 4312 RVA: 0x00047A9D File Offset: 0x00045C9D
					public void ScheduleTimeInitialize(DishIndicatorView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_info.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x060010D9 RID: 4313 RVA: 0x00047AD4 File Offset: 0x00045CD4
					public DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new DishIndicatorView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_info = this.forParameter_info.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x0400103D RID: 4157
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x0400103E RID: 4158
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x0400103F RID: 4159
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001040 RID: 4160
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CDishInfo> forParameter_info;

					// Token: 0x020005CB RID: 1483
					public struct Runtimes
					{
						// Token: 0x04001041 RID: 4161
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x04001042 RID: 4162
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x04001043 RID: 4163
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x04001044 RID: 4164
						public LambdaParameterValueProvider_IComponentData<CDishInfo>.Runtime runtime_info;
					}
				}
			}
		}

		// Token: 0x020005CC RID: 1484
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<DishIndicatorView.ViewData>
		{
			// Token: 0x060010DA RID: 4314 RVA: 0x00047B45 File Offset: 0x00045D45
			public bool IsChangedFrom(DishIndicatorView.ViewData check)
			{
				return this.Dish != check.Dish;
			}

			// Token: 0x04001045 RID: 4165
			[Key(0)]
			public int Dish;
		}
	}
}
