using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020001DE RID: 478
	public class UnlockEffectsFromAppliances : RestaurantSystem
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x0001CB18 File Offset: 0x0001AD18
		protected override void Initialise()
		{
			base.Initialise();
			this.AppliancesUnapplied = base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().All(new ComponentType[] { typeof(CAppliance) }).None(new ComponentType[] { typeof(UnlockEffectsFromAppliances.CEffectsApplied) }) });
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001CB8C File Offset: 0x0001AD8C
		protected override void OnUpdate()
		{
			using (EntityContext entityContext = EntityContext.WithTemporaryBuffer(base.EntityManager))
			{
				foreach (EntityData<CAppliance, NullType, NullType> entityData in EntityLookup.Create<CAppliance>(this.AppliancesUnapplied).Iterate())
				{
					Appliance appliance;
					if (GameData.Main.TryGet<Appliance>(entityData.Value1.ID, out appliance, false) && appliance.AppliesEffects != null)
					{
						for (int i = 0; i < appliance.AppliesEffects.Count; i++)
						{
							UnlockEffect unlockEffect = appliance.AppliesEffects[i];
							if (!(unlockEffect is ParameterEffect) && !(unlockEffect is GlobalEffect))
							{
								StatusEffect statusEffect = unlockEffect as StatusEffect;
								if (statusEffect == null)
								{
									ThemeAddEffect themeAddEffect = unlockEffect as ThemeAddEffect;
									if (themeAddEffect == null)
									{
										ShopEffect shopEffect = unlockEffect as ShopEffect;
										if (shopEffect == null)
										{
											StartBonusEffect startBonusEffect = unlockEffect as StartBonusEffect;
											if (startBonusEffect == null)
											{
												EnableGroupEffect enableGroupEffect = unlockEffect as EnableGroupEffect;
												if (enableGroupEffect == null)
												{
													CustomerSpawnEffect customerSpawnEffect = unlockEffect as CustomerSpawnEffect;
													if (customerSpawnEffect == null)
													{
														AddCardPackEffect addCardPackEffect = unlockEffect as AddCardPackEffect;
														if (addCardPackEffect != null)
														{
															entityContext.Set<CAddUnlockPack>(entityContext.CreateEntity(), new CAddUnlockPack
															{
																PackID = addCardPackEffect.Pack.ID
															});
														}
													}
													else
													{
														Entity entity = entityContext.CreateEntity();
														entityContext.Set<CCustomerSpawnModifier>(entity, new CCustomerSpawnModifier
														{
															BaseCustomerMultiplier = customerSpawnEffect.Base,
															PerDayCustomerMultiplier = customerSpawnEffect.PerDay
														});
													}
												}
												else
												{
													Entity entity2 = entityContext.CreateEntity();
													entityContext.Set<CCustomerSpawnDefinition>(entity2, new CCustomerSpawnDefinition(enableGroupEffect.Probability));
													entityContext.Set<CCustomerType>(entity2, new CCustomerType(enableGroupEffect.EnableType.ID));
												}
											}
											else
											{
												startBonusEffect.Apply(entityContext);
											}
										}
										else
										{
											shopEffect.Apply(entityContext);
										}
									}
									else
									{
										base.SetTheme(themeAddEffect.AddsTheme);
									}
								}
								else
								{
									base.AddStatus(statusEffect.Status);
								}
							}
							else
							{
								Debug.LogError(string.Format("Tried to add an effect {0} from an appliance, when this type is not supported", unlockEffect));
							}
						}
						break;
					}
				}
				base.EntityManager.AddComponent<UnlockEffectsFromAppliances.CEffectsApplied>(this.AppliancesUnapplied);
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000021E4 File Offset: 0x000003E4
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000476 RID: 1142
		private EntityQuery AppliancesUnapplied;

		// Token: 0x020001DF RID: 479
		public struct CEffectsApplied : IComponentData
		{
		}
	}
}
