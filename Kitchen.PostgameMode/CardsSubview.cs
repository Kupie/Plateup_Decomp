using System;
using System.Collections.Generic;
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
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class CardsSubview : UpdatableObjectView<CardsSubview.ViewData>
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00005E00 File Offset: 0x00004000
		protected override void UpdateData(CardsSubview.ViewData view_data)
		{
			if (this.Container)
			{
				global::UnityEngine.Object.Destroy(this.Container);
			}
			this.Container = new GameObject();
			this.Container.transform.parent = this.ContainerHolder;
			this.Container.transform.localRotation = Quaternion.identity;
			this.Container.transform.localScale = Vector3.one;
			Bounds bounds = default(Bounds);
			for (int i = 0; i < view_data.Unlocks.Count; i++)
			{
				int num = view_data.Unlocks[i];
				UnlockCardElement unlockCardElement = this.PlaceCard(num, i);
				bounds.Encapsulate(unlockCardElement.transform.localPosition);
			}
			this.Container.transform.localPosition = new Vector3(0f, 0f, -0.65f) - bounds.center;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005EE8 File Offset: 0x000040E8
		protected UnlockCardElement PlaceCard(int id, int index)
		{
			UnlockCardElement unlockCardElement = this.Add<UnlockCardElement>(this.Container.transform);
			unlockCardElement.transform.localRotation = Quaternion.identity;
			unlockCardElement.gameObject.SetActive(true);
			unlockCardElement.SetUIMode(false);
			unlockCardElement.SetUnlock(id);
			unlockCardElement.transform.localPosition = this.CardPosition(index);
			unlockCardElement.transform.localScale = Vector3.one * 0.5f;
			return unlockCardElement;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005F5C File Offset: 0x0000415C
		protected Vector3 CardPosition(int index)
		{
			int num = index % this.PerColumn;
			int num2 = (index - num) / this.PerColumn;
			return this.HorizontalOffset * (float)num2 + this.VerticalOffset * (float)num;
		}

		// Token: 0x04000096 RID: 150
		[SerializeField]
		[Header("Configuration")]
		private int PerColumn;

		// Token: 0x04000097 RID: 151
		[SerializeField]
		private Vector3 VerticalOffset;

		// Token: 0x04000098 RID: 152
		[SerializeField]
		private Vector3 HorizontalOffset;

		// Token: 0x04000099 RID: 153
		[SerializeField]
		[Header("References")]
		private Transform ContainerHolder;

		// Token: 0x0400009A RID: 154
		[Header("State")]
		private GameObject Container;

		// Token: 0x0200003C RID: 60
		public class UpdateView : IncrementalViewSystemBase<CardsSubview.ViewData>
		{
			// Token: 0x0600008A RID: 138 RVA: 0x00005FA4 File Offset: 0x000041A4
			protected override void OnUpdate()
			{
				CardsSubview.UpdateView.<>c__DisplayClass0_0 CS$<>8__locals1 = default(CardsSubview.UpdateView.<>c__DisplayClass0_0);
				CS$<>8__locals1.<>4__this = this;
				if (!base.HasSingleton<SEndgameStats>())
				{
					return;
				}
				try
				{
					DynamicBuffer<CEndgameUnlock> buffer = base.GetBuffer<CEndgameUnlock>(this._SingletonEntityQuery_SEndgameStats_22.GetSingletonEntity());
					CS$<>8__locals1.unlock_array = new List<int>();
					for (int i = 0; i < buffer.Length; i++)
					{
						if (!buffer[i].FromFranchise && buffer[i].Type == CardType.Default && buffer[i].Type == CardType.HalloweenTreat && buffer[i].Type == CardType.HalloweenTrick)
						{
							CS$<>8__locals1.unlock_array.Add(buffer[i].UnlockID);
						}
					}
					ForEachLambdaJobDescription entities = base.Entities;
					CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
				catch (ArgumentException)
				{
				}
			}

			// Token: 0x0600008C RID: 140 RVA: 0x00006178 File Offset: 0x00004378
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = CardsSubview.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SEndgameStats_22 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SEndgameStats>() });
			}

			// Token: 0x0600008D RID: 141 RVA: 0x000061E0 File Offset: 0x000043E0
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CNewsCards>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400009B RID: 155
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400009C RID: 156
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0400009D RID: 157
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SEndgameStats_22;

			// Token: 0x0200003E RID: 62
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000090 RID: 144 RVA: 0x00006268 File Offset: 0x00004468
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CNewsCards item)
				{
					this.<>4__this.SendUpdate(linked_view, new CardsSubview.ViewData
					{
						Unlocks = this.unlock_array
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x06000091 RID: 145 RVA: 0x000062A3 File Offset: 0x000044A3
				public void ReadFromDisplayClass(ref CardsSubview.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this.<>4__this = displayClass.<>4__this;
					this.unlock_array = displayClass.unlock_array;
				}

				// Token: 0x06000092 RID: 146 RVA: 0x000062BD File Offset: 0x000044BD
				public void WriteToDisplayClass(ref CardsSubview.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					displayClass.<>4__this = this.<>4__this;
					displayClass.unlock_array = this.unlock_array;
				}

				// Token: 0x06000093 RID: 147 RVA: 0x000062D8 File Offset: 0x000044D8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000094 RID: 148 RVA: 0x0000631C File Offset: 0x0000451C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						CNewsCards cnewsCards = runtimes.runtime_item.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in cnewsCards);
					}
				}

				// Token: 0x06000095 RID: 149 RVA: 0x000063A6 File Offset: 0x000045A6
				public void ScheduleTimeInitialize(CardsSubview.UpdateView componentSystem, ref CardsSubview.UpdateView.<>c__DisplayClass0_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000096 RID: 150 RVA: 0x000063C0 File Offset: 0x000045C0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040000A0 RID: 160
				public CardsSubview.UpdateView <>4__this;

				// Token: 0x040000A1 RID: 161
				public List<int> unlock_array;

				// Token: 0x040000A2 RID: 162
				private CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040000A3 RID: 163
				[NativeDisableUnsafePtrRestriction]
				private unsafe CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040000A4 RID: 164
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x0200003F RID: 63
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06000097 RID: 151 RVA: 0x000063E1 File Offset: 0x000045E1
					public void ScheduleTimeInitialize(CardsSubview.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_item.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06000098 RID: 152 RVA: 0x00006418 File Offset: 0x00004618
					public CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new CardsSubview.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_item = this.forParameter_item.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040000A5 RID: 165
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040000A6 RID: 166
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040000A7 RID: 167
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040000A8 RID: 168
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData_Tag<CNewsCards> forParameter_item;

					// Token: 0x02000040 RID: 64
					public struct Runtimes
					{
						// Token: 0x040000A9 RID: 169
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040000AA RID: 170
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040000AB RID: 171
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040000AC RID: 172
						public LambdaParameterValueProvider_IComponentData_Tag<CNewsCards>.Runtime runtime_item;
					}
				}
			}
		}

		// Token: 0x02000041 RID: 65
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<CardsSubview.ViewData>
		{
			// Token: 0x06000099 RID: 153 RVA: 0x0000648C File Offset: 0x0000468C
			public bool IsChangedFrom(CardsSubview.ViewData check)
			{
				if (check.Unlocks.Count != this.Unlocks.Count)
				{
					return true;
				}
				for (int i = 0; i < check.Unlocks.Count; i++)
				{
					if (this.Unlocks[i] != check.Unlocks[i])
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600009A RID: 154 RVA: 0x000064E6 File Offset: 0x000046E6
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<CardsSubview>(false);
			}

			// Token: 0x040000AD RID: 173
			[Key(0)]
			public List<int> Unlocks;
		}
	}
}
