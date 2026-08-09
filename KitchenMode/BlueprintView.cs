using System;
using System.Text;
using Kitchen.ShopBuilder;
using KitchenData;
using MessagePack;
using TMPro;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Entities.CodeGeneratedJobForEach;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Serialization;

namespace Kitchen
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	public class BlueprintView : UpdatableObjectView<BlueprintView.ViewData>
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x00022624 File Offset: 0x00020824
		protected override void UpdateData(BlueprintView.ViewData data)
		{
			base.RegisterDisposable<Material>(this.IconRenderer.material).SetTexture("_Image", PrefabSnapshot.GetSnapshot(GameData.Main.GetPrefab(data.IconPrefab), false));
			base.RegisterDisposable<Material>(this.IconRenderer.material).SetFloat("_IsBlowout", (float)(data.IsCopy ? 1 : 0));
			Appliance appliance;
			if (!GameData.Main.TryGet<Appliance>(data.IconPrefab, out appliance, false))
			{
				this.Title.text = data.IconPrefab.ToString();
				return;
			}
			this.Title.text = appliance.Name;
			this.Rarity.text = this.RarityLocalisation[appliance.RarityTier];
			StringBuilder stringBuilder = new StringBuilder();
			if (data.IsCopy)
			{
				stringBuilder.Append(this.Copy);
			}
			if (appliance.HasUpgrades)
			{
				stringBuilder.Append(this.Upgradable);
			}
			if (data.AnyEnchantingDesk && appliance.HasEnchantments)
			{
				stringBuilder.Append(this.Enchantable);
			}
			stringBuilder.Append((data.PlayerMoney >= data.Price) ? this.Affordable : this.Unaffordable);
			this.PriceIcon.text = stringBuilder.ToString();
			Color color;
			switch (data.Staple)
			{
			case ShopStapleType.NonStaple:
				color = (appliance.IsAnUpgrade ? new Color(0.26f, 0.83f, 1f) : new Color(1f, 1f, 1f));
				break;
			case ShopStapleType.FixedStaple:
				color = new Color(0.44f, 0.44f, 0.44f);
				break;
			case ShopStapleType.BonusStaple:
				color = new Color(1f, 0.26f, 0.82f);
				break;
			case ShopStapleType.WhenMissing:
				color = new Color(0.53f, 0.49f, 0.2f);
				break;
			default:
				color = new Color(1f, 1f, 1f);
				break;
			}
			Color color2 = color;
			float num;
			if (data.Staple == ShopStapleType.NonStaple)
			{
				num = (appliance.IsAnUpgrade ? 0.3f : 0f);
			}
			else
			{
				num = 0.2f;
			}
			float num2 = num;
			Material material = base.RegisterDisposable<Material>(this.Colour.material);
			material.SetFloat("_IsCopy", (float)(data.IsCopy ? 1 : 0));
			material.SetFloat("_HasColour", num2);
			material.SetFloat("_IsDiscount", (float)((data.Price < appliance.PurchaseCost) ? 1 : 0));
			material.color = color2;
			this.Rarity.color = color2;
		}

		// Token: 0x04000790 RID: 1936
		[Header("References")]
		[SerializeField]
		private TextMeshPro Title;

		// Token: 0x04000791 RID: 1937
		[SerializeField]
		private TextMeshPro Rarity;

		// Token: 0x04000792 RID: 1938
		[SerializeField]
		private MeshRenderer IconRenderer;

		// Token: 0x04000793 RID: 1939
		[SerializeField]
		private TextMeshPro PriceIcon;

		// Token: 0x04000794 RID: 1940
		[SerializeField]
		[FormerlySerializedAs("Localisation")]
		private RarityTierLocalisation RarityLocalisation;

		// Token: 0x04000795 RID: 1941
		[SerializeField]
		private MeshRenderer Colour;

		// Token: 0x04000796 RID: 1942
		private string Affordable = "<sprite name=\"coin\" color=#FF9800>";

		// Token: 0x04000797 RID: 1943
		private string Unaffordable = "<sprite name=\"coin\" color=#660700>";

		// Token: 0x04000798 RID: 1944
		private string Copy = "<sprite name=\"copy\" color=#ffffff>";

		// Token: 0x04000799 RID: 1945
		private string Upgradable = "<sprite name=\"upgrade\" color=#A8FF1E>";

		// Token: 0x0400079A RID: 1946
		private string Enchantable = "<sprite name=\"enchant\" color=#DA20FF>";

		// Token: 0x020002E9 RID: 745
		public class UpdateBlueprintView : IncrementalViewSystemBase<BlueprintView.ViewData>
		{
			// Token: 0x0600086C RID: 2156 RVA: 0x000228EC File Offset: 0x00020AEC
			protected override void Initialise()
			{
				base.Initialise();
				this.ShopBuilderOptions = base.GetEntityQuery(new ComponentType[] { typeof(CShopBuilderOption) });
				this.EnchantingDesks = base.GetEntityQuery(new ComponentType[] { typeof(CEnchantBlueprintAfterDuration) });
				base.RequireForUpdate(base.GetEntityQuery(new ComponentType[]
				{
					typeof(CApplianceBlueprint),
					typeof(CLinkedView)
				}));
			}

			// Token: 0x0600086D RID: 2157 RVA: 0x00022990 File Offset: 0x00020B90
			protected override void OnUpdate()
			{
				BlueprintView.UpdateBlueprintView.<>c__DisplayClass3_0 CS$<>8__locals1 = default(BlueprintView.UpdateBlueprintView.<>c__DisplayClass3_0);
				CS$<>8__locals1.<>4__this = this;
				CS$<>8__locals1.money = (base.HasSingleton<SMoney>() ? this._SingletonEntityQuery_SMoney_3.GetSingleton<SMoney>().Amount : 0);
				CS$<>8__locals1.opts = this.ShopBuilderOptions.ToComponentDataArray<CShopBuilderOption>(Allocator.Temp);
				ForEachLambdaJobDescription entities = base.Entities;
				BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0 <>c__DisplayClass_OnUpdate_LambdaJob = default(BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0);
				<>c__DisplayClass_OnUpdate_LambdaJob.ScheduleTimeInitialize(this, ref CS$<>8__locals1);
				base.CompleteDependency();
				EntityQuery entityQuery = this.<>OnUpdate_LambdaJob0_entityQuery;
				InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst = BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst;
				this.<>OnUpdate_LambdaJob0_profilerMarker.Begin();
				try
				{
					InternalCompilerInterface.RunJobChunk<BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0>(ref <>c__DisplayClass_OnUpdate_LambdaJob, entityQuery, s_RunWithoutJobSystemDelegateFieldNoBurst);
				}
				finally
				{
					this.<>OnUpdate_LambdaJob0_profilerMarker.End();
				}
				<>c__DisplayClass_OnUpdate_LambdaJob.WriteToDisplayClass(ref CS$<>8__locals1);
			}

			// Token: 0x0600086F RID: 2159 RVA: 0x00022A9C File Offset: 0x00020C9C
			protected internal override void OnCreateForCompiler()
			{
				base.OnCreateForCompiler();
				this.<>OnUpdate_LambdaJob0_entityQuery = BlueprintView.UpdateBlueprintView.<>GetEntityQuery_ForOnUpdate_LambdaJob0_From(this);
				BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.s_RunWithoutJobSystemDelegateFieldNoBurst = new InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate(BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.RunWithoutJobSystem);
				this.<>OnUpdate_LambdaJob0_profilerMarker = new ProfilerMarker("OnUpdate_LambdaJob0");
				this._SingletonEntityQuery_SMoney_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<SMoney>() });
			}

			// Token: 0x06000870 RID: 2160 RVA: 0x00022B04 File Offset: 0x00020D04
			public static EntityQuery <>GetEntityQuery_ForOnUpdate_LambdaJob0_From(ComponentSystemBase componentSystem)
			{
				EntityQueryDesc[] array = new EntityQueryDesc[1];
				EntityQueryDesc entityQueryDesc = new EntityQueryDesc();
				array[0] = entityQueryDesc;
				entityQueryDesc.All = new ComponentType[]
				{
					ComponentType.ReadOnly<CLinkedView>(),
					ComponentType.ReadOnly<CApplianceBlueprint>(),
					ComponentType.ReadOnly<CForSale>()
				};
				return componentSystem.GetEntityQuery(array);
			}

			// Token: 0x0400079B RID: 1947
			private EntityQuery ShopBuilderOptions;

			// Token: 0x0400079C RID: 1948
			private EntityQuery EnchantingDesks;

			// Token: 0x0400079D RID: 1949
			private EntityQuery <>OnUpdate_LambdaJob0_entityQuery;

			// Token: 0x0400079E RID: 1950
			private ProfilerMarker <>OnUpdate_LambdaJob0_profilerMarker;

			// Token: 0x0400079F RID: 1951
			[ReadOnly]
			private EntityQuery _SingletonEntityQuery_SMoney_3;

			// Token: 0x020002EB RID: 747
			[DOTSCompilerGenerated]
			private struct <>c__DisplayClass_OnUpdate_LambdaJob0 : IJobChunk
			{
				// Token: 0x06000873 RID: 2163 RVA: 0x00022B9C File Offset: 0x00020D9C
				internal void OriginalLambdaBody(Entity entity, int entityInQueryIndex, in CLinkedView linked_view, in CApplianceBlueprint appliance, in CForSale sale)
				{
					BlueprintView.ViewData viewData = new BlueprintView.ViewData
					{
						IconPrefab = appliance.Appliance,
						PlayerMoney = this.money,
						Price = sale.Price,
						IsCopy = appliance.IsCopy,
						AnyEnchantingDesk = !this.<>4__this.EnchantingDesks.IsEmpty
					};
					foreach (CShopBuilderOption cshopBuilderOption in this.opts)
					{
						if (cshopBuilderOption.Appliance == appliance.Appliance)
						{
							viewData.Staple = cshopBuilderOption.Staple;
							break;
						}
					}
					this.<>4__this.SendUpdate(linked_view, viewData, MessageType.SpecificViewUpdate, 0);
				}

				// Token: 0x06000874 RID: 2164 RVA: 0x00022C7C File Offset: 0x00020E7C
				public void ReadFromDisplayClass(ref BlueprintView.UpdateBlueprintView.<>c__DisplayClass3_0 displayClass)
				{
					this.money = displayClass.money;
					this.<>4__this = displayClass.<>4__this;
					this.opts = displayClass.opts;
				}

				// Token: 0x06000875 RID: 2165 RVA: 0x00022CA2 File Offset: 0x00020EA2
				public void WriteToDisplayClass(ref BlueprintView.UpdateBlueprintView.<>c__DisplayClass3_0 displayClass)
				{
					displayClass.money = this.money;
					displayClass.<>4__this = this.<>4__this;
					displayClass.opts = this.opts;
				}

				// Token: 0x06000876 RID: 2166 RVA: 0x00022CC8 File Offset: 0x00020EC8
				public unsafe void Execute(ArchetypeChunk chunk, int chunkIndex, int firstEntityIndex)
				{
					BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes = this._lambdaParameterValueProviders.PrepareToExecuteOnEntitiesInMethod(ref chunk, chunkIndex, firstEntityIndex);
					this._runtimes = &runtimes;
					this.IterateEntities(ref chunk, ref *this._runtimes);
				}

				// Token: 0x06000877 RID: 2167 RVA: 0x00022D0C File Offset: 0x00020F0C
				public unsafe void IterateEntities(ref ArchetypeChunk chunk, ref BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes runtimes)
				{
					int count = chunk.Count;
					for (int i = 0; i < count; i++)
					{
						this.OriginalLambdaBody(*runtimes.runtime_entity.For(i), runtimes.runtime_entityInQueryIndex.For(i), runtimes.runtime_linked_view.For(i), runtimes.runtime_appliance.For(i), runtimes.runtime_sale.For(i));
					}
				}

				// Token: 0x06000878 RID: 2168 RVA: 0x00022D9D File Offset: 0x00020F9D
				public void ScheduleTimeInitialize(BlueprintView.UpdateBlueprintView componentSystem, ref BlueprintView.UpdateBlueprintView.<>c__DisplayClass3_0 displayClass)
				{
					this._lambdaParameterValueProviders.ScheduleTimeInitialize(componentSystem);
					this.ReadFromDisplayClass(ref displayClass);
				}

				// Token: 0x06000879 RID: 2169 RVA: 0x00022DB8 File Offset: 0x00020FB8
				public unsafe static void RunWithoutJobSystem(ArchetypeChunkIterator* archetypeChunkIterator, void* jobData)
				{
					ref BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0 ptr = ref UnsafeUtility.AsRef<BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0>(jobData);
					(ref ptr).RunWithoutJobs(ref *archetypeChunkIterator);
				}

				// Token: 0x040007A3 RID: 1955
				public int money;

				// Token: 0x040007A4 RID: 1956
				public BlueprintView.UpdateBlueprintView <>4__this;

				// Token: 0x040007A5 RID: 1957
				public NativeArray<CShopBuilderOption> opts;

				// Token: 0x040007A6 RID: 1958
				private BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders _lambdaParameterValueProviders;

				// Token: 0x040007A7 RID: 1959
				[NativeDisableUnsafePtrRestriction]
				private unsafe BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes* _runtimes;

				// Token: 0x040007A8 RID: 1960
				static InternalCompilerInterface.JobChunkRunWithoutJobSystemDelegate s_RunWithoutJobSystemDelegateFieldNoBurst;

				// Token: 0x020002EC RID: 748
				private struct LambdaParameterValueProviders
				{
					// Token: 0x0600087A RID: 2170 RVA: 0x00022DDC File Offset: 0x00020FDC
					public void ScheduleTimeInitialize(BlueprintView.UpdateBlueprintView componentSystem)
					{
						this.forParameter_entity.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_entityInQueryIndex.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_linked_view.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_appliance.ScheduleTimeInitialize(componentSystem, true);
						this.forParameter_sale.ScheduleTimeInitialize(componentSystem, true);
					}

					// Token: 0x0600087B RID: 2171 RVA: 0x00022E2C File Offset: 0x0002102C
					public BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes PrepareToExecuteOnEntitiesInMethod(ref ArchetypeChunk p0, int p1, int p2)
					{
						return new BlueprintView.UpdateBlueprintView.<>c__DisplayClass_OnUpdate_LambdaJob0.LambdaParameterValueProviders.Runtimes
						{
							runtime_entity = this.forParameter_entity.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_entityInQueryIndex = this.forParameter_entityInQueryIndex.PrepareToExecuteOnEntitiesIn(ref p0, p1, p2),
							runtime_linked_view = this.forParameter_linked_view.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_appliance = this.forParameter_appliance.PrepareToExecuteOnEntitiesIn(ref p0),
							runtime_sale = this.forParameter_sale.PrepareToExecuteOnEntitiesIn(ref p0)
						};
					}

					// Token: 0x040007A9 RID: 1961
					[ReadOnly]
					private LambdaParameterValueProvider_Entity forParameter_entity;

					// Token: 0x040007AA RID: 1962
					[ReadOnly]
					private LambdaParameterValueProvider_EntityInQueryIndex forParameter_entityInQueryIndex;

					// Token: 0x040007AB RID: 1963
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CLinkedView> forParameter_linked_view;

					// Token: 0x040007AC RID: 1964
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CApplianceBlueprint> forParameter_appliance;

					// Token: 0x040007AD RID: 1965
					[ReadOnly]
					private LambdaParameterValueProvider_IComponentData<CForSale> forParameter_sale;

					// Token: 0x020002ED RID: 749
					public struct Runtimes
					{
						// Token: 0x040007AE RID: 1966
						public LambdaParameterValueProvider_Entity.Runtime runtime_entity;

						// Token: 0x040007AF RID: 1967
						public LambdaParameterValueProvider_EntityInQueryIndex.Runtime runtime_entityInQueryIndex;

						// Token: 0x040007B0 RID: 1968
						public LambdaParameterValueProvider_IComponentData<CLinkedView>.Runtime runtime_linked_view;

						// Token: 0x040007B1 RID: 1969
						public LambdaParameterValueProvider_IComponentData<CApplianceBlueprint>.Runtime runtime_appliance;

						// Token: 0x040007B2 RID: 1970
						public LambdaParameterValueProvider_IComponentData<CForSale>.Runtime runtime_sale;
					}
				}
			}
		}

		// Token: 0x020002EE RID: 750
		[MessagePackObject(false)]
		[Serializable]
		public struct ViewData : ISpecificViewData, IViewData, IViewResponseData, IViewData.ICheckForChanges<BlueprintView.ViewData>
		{
			// Token: 0x0600087C RID: 2172 RVA: 0x00022EB2 File Offset: 0x000210B2
			public IUpdatableObject GetRelevantSubview(IObjectView view)
			{
				return view.GetSubView<BlueprintView>(false);
			}

			// Token: 0x0600087D RID: 2173 RVA: 0x00022EBC File Offset: 0x000210BC
			public bool IsChangedFrom(BlueprintView.ViewData check)
			{
				return this.IconPrefab != check.IconPrefab || this.PlayerMoney != check.PlayerMoney || this.Price != check.Price || this.IsCopy != check.IsCopy || this.Staple != check.Staple || this.AnyEnchantingDesk != check.AnyEnchantingDesk;
			}

			// Token: 0x040007B3 RID: 1971
			[Key(0)]
			public int IconPrefab;

			// Token: 0x040007B4 RID: 1972
			[Key(1)]
			public int PlayerMoney;

			// Token: 0x040007B5 RID: 1973
			[Key(2)]
			public int Price;

			// Token: 0x040007B6 RID: 1974
			[Key(3)]
			public bool IsCopy;

			// Token: 0x040007B7 RID: 1975
			[Key(4)]
			public ShopStapleType Staple;

			// Token: 0x040007B8 RID: 1976
			[Key(5)]
			public bool AnyEnchantingDesk;
		}
	}
}
