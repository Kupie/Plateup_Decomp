using System;
using System.Collections.Generic;
using KitchenData;
using MessagePack;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005D4 RID: 1492
	[Serializable]
	public class ItemCollectionView : UpdatableObjectView<ItemCollectionView.ViewData>
	{
		// Token: 0x060010ED RID: 4333 RVA: 0x00047FAC File Offset: 0x000461AC
		public override void Initialise()
		{
			base.Initialise();
			this.Template.SetActive(false);
			this.DrawnItems = Array.Empty<ItemCollectionView.DrawnItem>();
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0000224F File Offset: 0x0000044F
		protected override void UpdatePosition()
		{
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00047FCC File Offset: 0x000461CC
		protected override void UpdateData(ItemCollectionView.ViewData view_data)
		{
			ItemCollectionView.ViewData data = this.Data;
			this.Data = view_data;
			if (this.DrawnItems.Length != this.Data.Items.Count)
			{
				for (int i = 0; i < this.DrawnItems.Length; i++)
				{
					GameObject @object = this.DrawnItems[i].Object;
					if (@object != null)
					{
						global::UnityEngine.Object.Destroy(@object);
					}
				}
				this.DrawnItems = new ItemCollectionView.DrawnItem[this.Data.Items.Count];
			}
			for (int j = 0; j < this.DrawnItems.Length; j++)
			{
				if (this.Data.Items[j].ItemID == 0)
				{
					GameObject object2 = this.DrawnItems[j].Object;
					if (object2 != null)
					{
						global::UnityEngine.Object.Destroy(object2);
					}
				}
				else
				{
					if (!this.DrawnItems[j].Matches(this.Data.Items[j]))
					{
						this.UpdateDrawnItem(j, this.Data.Items[j]);
					}
					int num = 0;
					int num2 = 0;
					int num3 = -1;
					for (int k = 0; k < this.DrawnItems.Length; k++)
					{
						if (j == k)
						{
							num2 = num;
						}
						else if (this.Data.Items[k].IsComplete == this.Data.Items[j].IsComplete && this.Data.Items[k].SeatPosition == this.Data.Items[j].SeatPosition)
						{
							if (j > k)
							{
								num3 = k;
							}
							num++;
						}
					}
					ItemRequestHolder component = this.DrawnItems[j].Object.GetComponent<ItemRequestHolder>();
					if (!this.Data.Items[j].IsComplete && num3 >= 0 && this.Data.Items[j].Components.IsEquivalent(this.Data.Items[num3].Components, false))
					{
						foreach (ColourBlindMode colourBlindMode in component.Container.GetComponentsInChildren<ColourBlindMode>())
						{
							colourBlindMode.ShowInColourblindMode = false;
							colourBlindMode.ShowInNonColourblindMode = false;
						}
					}
					float num4 = 0.4f;
					float num5 = (this.Data.Items[j].IsComplete ? 0.3f : 0.5f);
					float num6 = ((float)num2 - 0.5f * (float)num) * num5;
					Vector3 vector = this.Data.Items[j].SeatPosition - this.Data.Items[j].TablePosition;
					Vector3 vector2 = (this.Data.Items[j].IsComplete ? new Vector3(vector.z, 0f, -vector.x) : new Vector3(1f, 0f, 0f));
					Vector3 vector3 = (this.Data.Items[j].IsComplete ? (this.Data.Items[j].SeatPosition * num4 + this.Data.Items[j].TablePosition * (1f - num4)) : (this.Data.Items[j].SeatPosition + new Vector3(0f, 0f, -0.4f)));
					vector3.y = (this.Data.Items[j].IsComplete ? 0.5f : 1.5f);
					this.DrawnItems[j].Object.transform.position = vector3 + num6 * vector2;
					if (this.Data.Items[j].IsComplete)
					{
						this.DrawnItems[j].Item.transform.localRotation = Quaternion.LookRotation(vector, Vector3.up);
					}
					if (this.DrawnItems[j].IsComplete != this.Data.Items[j].IsComplete)
					{
						this.DrawnItems[j].IsComplete = this.Data.Items[j].IsComplete;
						this.DrawnItems[j].Holder.Effect.enabled = !this.Data.Items[j].IsComplete;
						this.DrawnItems[j].Holder.Animator.SetBool(ItemCollectionView.IsEating, this.Data.Items[j].IsComplete);
						this.DrawnItems[j].Item.transform.localScale = (this.DrawnItems[j].IsComplete ? this.OnTableScale : this.WhileOrderingScale);
					}
					this.DrawnItems[j].IsSatisfiedBySharer = this.Data.Items[j].IsSatisfiedBySharer;
				}
			}
			foreach (ItemCollectionView.DrawnItem drawnItem in this.DrawnItems)
			{
				drawnItem.Object.GetComponent<ItemRequestHolder>().Container.SetActive(!drawnItem.IsSatisfiedBySharer && (!view_data.IsHidden || drawnItem.IsComplete));
			}
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x00048588 File Offset: 0x00046788
		protected void UpdateDrawnItem(int index, ItemCollectionView.ItemData item_info)
		{
			if (this.DrawnItems[index].Object != null)
			{
				global::UnityEngine.Object.Destroy(this.DrawnItems[index].Object);
			}
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.Template, this.Container.transform, true);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.SetActive(true);
			ItemRequestHolder component = gameObject.GetComponent<ItemRequestHolder>();
			component.SideHighlighter.SetActive(item_info.IsSide);
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(GameData.Main.GetPrefab(item_info.ItemID), component.Container.transform, true);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = (item_info.IsComplete ? this.OnTableScale : this.WhileOrderingScale);
			IItemSpecificView component2 = gameObject2.GetComponent<IItemSpecificView>();
			if (component2 != null)
			{
				component2.PerformUpdate(item_info.ItemID, item_info.Components, !item_info.IsComplete);
			}
			component.Animator.Update(global::UnityEngine.Random.value);
			this.DrawnItems[index].Item = gameObject2;
			this.DrawnItems[index].Holder = component;
			this.DrawnItems[index].Object = gameObject;
			this.DrawnItems[index].ID = item_info.ItemID;
			this.DrawnItems[index].Components = item_info.Components;
		}

		// Token: 0x0400105C RID: 4188
		[Header("References")]
		[SerializeField]
		private GameObject Container;

		// Token: 0x0400105D RID: 4189
		[SerializeField]
		private GameObject Template;

		// Token: 0x0400105E RID: 4190
		[Header("State")]
		private ItemCollectionView.DrawnItem[] DrawnItems;

		// Token: 0x0400105F RID: 4191
		private ItemCollectionView.ViewData Data;

		// Token: 0x04001060 RID: 4192
		[SerializeField]
		[Header("Configuration")]
		private Vector3 OnTableScale = new Vector3(0.8f, 0.8f, 0.8f);

		// Token: 0x04001061 RID: 4193
		[SerializeField]
		private Vector3 WhileOrderingScale = new Vector3(1.1f, 1.1f, 1.1f);

		// Token: 0x04001062 RID: 4194
		private static readonly int IsEating = Animator.StringToHash("IsEating");

		// Token: 0x04001063 RID: 4195
		private static readonly int IsHidden = Animator.StringToHash("IsHidden");

		// Token: 0x020005D5 RID: 1493
		public class UpdateView : GameViewSystemBase<ItemCollectionView.ViewData>
		{
			// Token: 0x060010F3 RID: 4339 RVA: 0x00048774 File Offset: 0x00046974
			protected override void Initialise()
			{
				base.Initialise();
				base.RequireSingletonForUpdate<SAssetDirectory>();
				this.Players = base.GetEntityQuery(new ComponentType[]
				{
					typeof(CPlayer),
					typeof(CPosition)
				});
			}

			// Token: 0x060010F4 RID: 4340 RVA: 0x000487CC File Offset: 0x000469CC
			protected override void OnUpdate()
			{
				ItemCollectionView.UpdateView.<>c__DisplayClass2_0 CS$<>8__locals1 = default(ItemCollectionView.UpdateView.<>c__DisplayClass2_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.ecb = base.GetCommandBuffer(ECB.End);
				CS$<>8__locals1.hide_when_not_close = base.HasStatus(RestaurantStatus.OrdersOnlyWhenClose);
				CS$<>8__locals1.player_positions = this.Players.ToComponentDataArray<CPosition>(Allocator.TempJob);
				try
				{
					ForEachLambdaJobDescription entities = base.Entities;
					ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0);
					<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
					base.CompleteDependency();
					EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
					InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
					this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
					try
					{
						InternalCompilerInterface.RunJobChunk<ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
					}
					finally
					{
						this.<>OnUpdate_LambdaJob0_profilerMarker.End();
					}
					<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
				}
				finally
				{
					((IDisposable)CS$<>8__locals1.player_positions).Dispose();
				}
			}

			// Token: 0x060010F6 RID: 4342 RVA: 0x000488E8 File Offset: 0x00046AE8
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = ItemCollectionView.UpdateView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
			}

			// Token: 0x060010F7 RID: 4343 RVA: 0x00048920 File Offset: 0x00046B20
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CInterfaceOf>(),
					ComponentType.ReadOnly<CDisplayedItem>(),
					ComponentType.ReadOnly<CPosition>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x04001064 RID: 4196
			private EntityQuery Players;

			// Token: 0x04001065 RID: 4197
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x04001066 RID: 4198
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x020005D7 RID: 1495
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x060010FA RID: 4346 RVA: 0x000489C8 File Offset: 0x00046BC8
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CInterfaceOf relates, in DynamicBuffer<CDisplayedItem> items, in CPosition pos)
				{
					if (!this._ComponentDataFromEntity_CHasItemCollectionIndicator_0.HasComponent(relates))
					{
						this.ecb.DestroyEntity(entity);
						return;
					}
					bool flag = false;
					if (this.hide_when_not_close)
					{
						bool flag2 = false;
						using (NativeArray<CPosition>.Enumerator enumerator = this.player_positions.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								if ((enumerator.Current.Position - pos).Chebyshev() < 2f)
								{
									flag2 = true;
									break;
								}
							}
						}
						if (!flag2)
						{
							flag = true;
						}
					}
					List<ItemCollectionView.ItemData> list = new List<ItemCollectionView.ItemData>();
					int num = 0;
					for (;;)
					{
						int num2 = num;
						DynamicBuffer<CDisplayedItem> dynamicBuffer = items;
						if (num2 >= dynamicBuffer.Length)
						{
							goto Block_7;
						}
						GenericSystemBase genericSystemBase = this.<>4__this;
						dynamicBuffer = items;
						CItem citem;
						if (!genericSystemBase.Require<CItem>(dynamicBuffer[num].Item, out citem))
						{
							break;
						}
						List<ItemCollectionView.ItemData> list2 = list;
						ItemCollectionView.ItemData itemData = default(ItemCollectionView.ItemData);
						dynamicBuffer = items;
						itemData.IsComplete = dynamicBuffer[num].IsComplete;
						dynamicBuffer = items;
						itemData.IsSide = dynamicBuffer[num].IsSide;
						dynamicBuffer = items;
						itemData.ItemID = dynamicBuffer[num].ItemID;
						dynamicBuffer = items;
						itemData.SeatPosition = dynamicBuffer[num].SeatPosition;
						dynamicBuffer = items;
						itemData.TablePosition = dynamicBuffer[num].TablePosition;
						itemData.Components = citem.Items;
						dynamicBuffer = items;
						itemData.IsSatisfiedBySharer = dynamicBuffer[num].IsSatisfiedBySharer;
						list2.Add(itemData);
						dynamicBuffer = items;
						if (dynamicBuffer[num].ShowExtra)
						{
							List<ItemCollectionView.ItemData> list3 = list;
							itemData = default(ItemCollectionView.ItemData);
							itemData.IsComplete = false;
							dynamicBuffer = items;
							itemData.ItemID = dynamicBuffer[num].ExtraID;
							dynamicBuffer = items;
							itemData.SeatPosition = dynamicBuffer[num].SeatPosition;
							dynamicBuffer = items;
							itemData.TablePosition = dynamicBuffer[num].TablePosition;
							dynamicBuffer = items;
							itemData.Components = new ItemList(dynamicBuffer[num].ExtraID);
							list3.Add(itemData);
						}
						num++;
					}
					return;
					Block_7:
					this.<>4__this.SendUpdate(linked_view, new ItemCollectionView.ViewData
					{
						IsHidden = flag,
						Items = list
					}, MessageType.ViewUpdate, 0);
				}

				// Token: 0x060010FB RID: 4347 RVA: 0x00048C78 File Offset: 0x00046E78
				public void ReadFromDisplayClass(ref ItemCollectionView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this.ecb = displayClass.ecb;
					this.hide_when_not_close = displayClass.hide_when_not_close;
					this.player_positions = displayClass.player_positions;
					this.<>4__this = displayClass.<>4__this;
				}

				// Token: 0x060010FC RID: 4348 RVA: 0x00048CAA File Offset: 0x00046EAA
				public void WriteToDisplayClass(ref ItemCollectionView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					displayClass.ecb = this.ecb;
					displayClass.hide_when_not_close = this.hide_when_not_close;
					displayClass.player_positions = this.player_positions;
					displayClass.<>4__this = this.<>4__this;
				}

				// Token: 0x060010FD RID: 4349 RVA: 0x00048CDC File Offset: 0x00046EDC
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x060010FE RID: 4350 RVA: 0x00048D20 File Offset: 0x00046F20
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						Entity entity = *runtimes.runtime_entity.For(i);
						int num = runtimes.runtime_entityInQueryIndex.For(i);
						ref CLinkedView ptr = ref runtimes.runtime_linked_view.For(i);
						ref CInterfaceOf ptr2 = ref runtimes.runtime_relates.For(i);
						DynamicBuffer<CDisplayedItem> dynamicBuffer = runtimes.runtime_items.For(i);
						this.OriginalLambdaBody(entity, num, in ptr, in ptr2, in dynamicBuffer, runtimes.runtime_pos.For(i));
					}
				}

				// Token: 0x060010FF RID: 4351 RVA: 0x00048DC8 File Offset: 0x00046FC8
				public void ScheduleTimeInitialize(ItemCollectionView.UpdateView componentSystem, ref ItemCollectionView.UpdateView.<>c__DisplayClass2_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
					this._ComponentDataFromEntity_CHasItemCollectionIndicator_0 = componentSystem.GetComponentDataFromEntity<CHasItemCollectionIndicator>(true);
				}

				// Token: 0x06001100 RID: 4352 RVA: 0x00048DF0 File Offset: 0x00046FF0
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x0400106B RID: 4203
				public EntityCommandBuffer ecb;

				// Token: 0x0400106C RID: 4204
				public bool hide_when_not_close;

				// Token: 0x0400106D RID: 4205
				public NativeArray<CPosition> player_positions;

				// Token: 0x0400106E RID: 4206
				public ItemCollectionView.UpdateView <>4__this;

				// Token: 0x0400106F RID: 4207
				[NoAlias]
				[ReadOnly]
				private ComponentDataFromEntity<CHasItemCollectionIndicator> _ComponentDataFromEntity_CHasItemCollectionIndicator_0;

				// Token: 0x04001070 RID: 4208
				private ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x04001071 RID: 4209
				[NativeDisableUnsafePtrRestriction]
				private unsafe ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x04001072 RID: 4210
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020005D8 RID: 1496
				private struct LambdaParameterValueProviders
				{
					// Token: 0x06001101 RID: 4353 RVA: 0x00048E14 File Offset: 0x00047014
					public void ScheduleTimeInitialize(ItemCollectionView.UpdateView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_relates.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_items.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_pos.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x06001102 RID: 4354 RVA: 0x00048E70 File Offset: 0x00047070
					public ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new ItemCollectionView.UpdateView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_relates = this.forParameter_relates.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_items = this.forParameter_items.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_pos = this.forParameter_pos.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x04001073 RID: 4211
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x04001074 RID: 4212
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x04001075 RID: 4213
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x04001076 RID: 4214
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CInterfaceOf> forParameter_relates;

					// Token: 0x04001077 RID: 4215
					[ReadOnly]
					private LambdaParameterValueProvider_DynamicBuffer<CDisplayedItem> forParameter_items;

					// Token: 0x04001078 RID: 4216
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CPosition> forParameter_pos;

					// Token: 0x020005D9 RID: 1497
					public struct Runtimes
					{
						// Token: 0x04001079 RID: 4217
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x0400107A RID: 4218
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x0400107B RID: 4219
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x0400107C RID: 4220
						public LambdaParameterValueProvider_IComponentData<CInterfaceOf>.Runtime runtime_relates;

						// Token: 0x0400107D RID: 4221
						public LambdaParameterValueProvider_DynamicBuffer<CDisplayedItem>.Runtime runtime_items;

						// Token: 0x0400107E RID: 4222
						public LambdaParameterValueProvider_IComponentData<CPosition>.Runtime runtime_pos;
					}
				}
			}
		}

		// Token: 0x020005DA RID: 1498
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : IViewData, IViewResponseData, IViewData.ICheckForChanges<ItemCollectionView.ViewData>
		{
			// Token: 0x06001103 RID: 4355 RVA: 0x00048F0C File Offset: 0x0004710C
			public bool IsChangedFrom(ItemCollectionView.ViewData check)
			{
				if (this.IsHidden != check.IsHidden)
				{
					return true;
				}
				if (this.Items.Count != check.Items.Count)
				{
					return true;
				}
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (this.Items[i].IsChangedFrom(check.Items[i]))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x0400107F RID: 4223
			[Key(0)]
			public List<ItemCollectionView.ItemData> Items;

			// Token: 0x04001080 RID: 4224
			[Key(1)]
			public bool IsHidden;
		}

		// Token: 0x020005DB RID: 1499
		[MessagePackObject(false)]
		[Serializable]
		public struct ItemData : IViewData.ICheckForChanges<ItemCollectionView.ItemData>
		{
			// Token: 0x06001104 RID: 4356 RVA: 0x00048F80 File Offset: 0x00047180
			public bool IsChangedFrom(ItemCollectionView.ItemData check)
			{
				if (this.IsComplete != check.IsComplete || (this.SeatPosition - check.SeatPosition).sqrMagnitude > 0.01f || (this.TablePosition - check.TablePosition).sqrMagnitude > 0.01f || this.ItemID != check.ItemID || this.IsSide != check.IsSide || this.ShowExtra != check.ShowExtra || this.ExtraID != check.ExtraID || this.IsSatisfiedBySharer != check.IsSatisfiedBySharer)
				{
					return true;
				}
				if (this.Components.Count != check.Components.Count)
				{
					return true;
				}
				for (int i = 0; i < this.Components.Count; i++)
				{
					if (this.Components[i] != check.Components[i])
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x04001081 RID: 4225
			[Key(0)]
			public bool IsComplete;

			// Token: 0x04001082 RID: 4226
			[Key(1)]
			public Vector3 SeatPosition;

			// Token: 0x04001083 RID: 4227
			[Key(2)]
			public int ItemID;

			// Token: 0x04001084 RID: 4228
			[Key(3)]
			public bool IsSide;

			// Token: 0x04001085 RID: 4229
			[Key(4)]
			public ItemList Components;

			// Token: 0x04001086 RID: 4230
			[Key(5)]
			public Vector3 TablePosition;

			// Token: 0x04001087 RID: 4231
			[Key(6)]
			public bool ShowExtra;

			// Token: 0x04001088 RID: 4232
			[Key(7)]
			public int ExtraID;

			// Token: 0x04001089 RID: 4233
			[Key(8)]
			public bool IsSatisfiedBySharer;
		}

		// Token: 0x020005DC RID: 1500
		public struct DrawnItem
		{
			// Token: 0x06001105 RID: 4357 RVA: 0x00049075 File Offset: 0x00047275
			public bool Matches(ItemCollectionView.ItemData data)
			{
				return this.ID == data.ItemID && this.Components.IsEquivalent(data.Components, false);
			}

			// Token: 0x0400108A RID: 4234
			public GameObject Item;

			// Token: 0x0400108B RID: 4235
			public GameObject Object;

			// Token: 0x0400108C RID: 4236
			public ItemRequestHolder Holder;

			// Token: 0x0400108D RID: 4237
			public int ID;

			// Token: 0x0400108E RID: 4238
			public int Count;

			// Token: 0x0400108F RID: 4239
			public bool IsComplete;

			// Token: 0x04001090 RID: 4240
			public bool IsSatisfiedBySharer;

			// Token: 0x04001091 RID: 4241
			public ItemList Components;
		}
	}
}
