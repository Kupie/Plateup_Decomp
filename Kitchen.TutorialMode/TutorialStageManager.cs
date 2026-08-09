using System;
using System.Collections.Generic;
using Controllers;
using Kitchen.Modules;
using KitchenData;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x0200001A RID: 26
	public class TutorialStageManager : TutorialSystem
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000037E0 File Offset: 0x000019E0
		private void PerformAction(TutorialAction action)
		{
			TutorialSpawnAppliance tutorialSpawnAppliance = action as TutorialSpawnAppliance;
			if (tutorialSpawnAppliance != null)
			{
				this.SpawnAppliance(tutorialSpawnAppliance);
				return;
			}
			TutorialSpawnTable tutorialSpawnTable = action as TutorialSpawnTable;
			if (tutorialSpawnTable != null)
			{
				this.SpawnTable(tutorialSpawnTable);
				return;
			}
			TutorialSpawnCustomer tutorialSpawnCustomer = action as TutorialSpawnCustomer;
			if (tutorialSpawnCustomer != null)
			{
				this.SpawnCustomer(tutorialSpawnCustomer);
				return;
			}
			TutorialAddMenuItem tutorialAddMenuItem = action as TutorialAddMenuItem;
			if (tutorialAddMenuItem != null)
			{
				this.RecreateMenu(tutorialAddMenuItem);
				return;
			}
			TutorialCleanUp tutorialCleanUp = action as TutorialCleanUp;
			if (tutorialCleanUp != null)
			{
				this.Clean(tutorialCleanUp);
				return;
			}
			TutorialSpawnItem tutorialSpawnItem = action as TutorialSpawnItem;
			if (tutorialSpawnItem != null)
			{
				this.SpawnItem(tutorialSpawnItem);
				return;
			}
			TutorialSetFire tutorialSetFire = action as TutorialSetFire;
			if (tutorialSetFire == null)
			{
				return;
			}
			this.SetFire(tutorialSetFire);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003874 File Offset: 0x00001A74
		private void SetFire(TutorialSetFire action)
		{
			foreach (Entity entity in base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CAppliance)
			}).ToEntityArray(Allocator.Temp))
			{
				if ((base.GetComponent<CPosition>(entity) - action.Position).Chebyshev() < 0.5f)
				{
					base.EntityManager.AddComponent<CIsOnFire>(entity);
					break;
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003934 File Offset: 0x00001B34
		private void Clean(TutorialCleanUp action)
		{
			foreach (Entity entity in base.GetEntityQuery(new ComponentType[] { typeof(CApplianceTable) }).ToEntityArray(Allocator.Temp))
			{
				Entity heldItem = base.GetComponent<CItemHolder>(entity).HeldItem;
				if (heldItem != default(Entity))
				{
					base.EntityManager.DestroyEntity(heldItem);
				}
				if (base.HasComponent<CTableSpawnDirt>(entity))
				{
					base.EntityManager.RemoveComponent<CTableSpawnDirt>(entity);
				}
				if (base.EntityManager.HasComponent<CDirtItem>(entity))
				{
					base.GetBuffer<CDirtItem>(entity).Clear();
				}
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003A18 File Offset: 0x00001C18
		private void SpawnItem(TutorialSpawnItem action)
		{
			foreach (Entity entity in base.GetEntityQuery(new ComponentType[]
			{
				typeof(CPosition),
				typeof(CItemHolder)
			}).ToEntityArray(Allocator.Temp))
			{
				if ((base.GetComponent<CPosition>(entity) - action.Position).Chebyshev() < 0.5f)
				{
					Entity heldItem = base.GetComponent<CItemHolder>(entity).HeldItem;
					if (heldItem != default(Entity))
					{
						base.EntityManager.DestroyEntity(heldItem);
					}
					Entity entity2 = base.EntityManager.CreateEntity(new ComponentType[] { typeof(CCreateItem) });
					base.EntityManager.SetComponentData<CCreateItem>(entity2, new CCreateItem
					{
						ID = action.ItemGroup,
						Holder = entity
					});
					break;
				}
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003B60 File Offset: 0x00001D60
		private void SpawnAppliance(TutorialSpawnAppliance action)
		{
			if (action.IsProvider)
			{
				Item item = base.Data.Get<Item>(action.ApplianceOrItem);
				Entity entity = base.Create(item.DedicatedProvider, action.Position, action.Facing);
				base.EntityManager.AddComponentData<CItemProvider>(entity, CItemProvider.InfiniteItemProvider(item.ID));
				return;
			}
			base.Create(base.Data.Get<Appliance>(action.ApplianceOrItem), action.Position, action.Facing);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003BE0 File Offset: 0x00001DE0
		private void SpawnTable(TutorialSpawnTable action)
		{
			Entity entity = base.Create(AssetReference.TutorialTable, action.Position, action.Facing);
			Entity entity2 = base.Create(AssetReference.TutorialChair, action.Position - action.Facing, -action.Facing);
			Entity entity3 = base.Create(AssetReference.TutorialChair, action.Position + action.Facing, action.Facing);
			base.EntityManager.AddComponentData<CInteractionProxy>(entity2, new CInteractionProxy
			{
				Target = entity,
				IsActive = true
			});
			base.EntityManager.AddComponentData<CInteractionProxy>(entity2, new CInteractionProxy
			{
				Target = entity,
				IsActive = true
			});
			base.EntityManager.AddComponent<CApplianceChair>(entity2);
			base.EntityManager.AddComponent<CApplianceChair>(entity3);
			if (!base.HasSingleton<SPerformTableUpdate>())
			{
				base.EntityManager.CreateEntity(new ComponentType[] { typeof(SPerformTableUpdate) });
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003CF8 File Offset: 0x00001EF8
		protected void RecreateMenu(TutorialAddMenuItem action)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CMenuItem),
				typeof(CAvailableIngredient),
				typeof(CMenuItemMain)
			});
			base.EntityManager.AddComponentData<CMenuItem>(entity, new CMenuItem
			{
				Item = action.MenuItem,
				Weight = 1f,
				Phase = action.Phase
			});
			switch (action.Phase)
			{
			case MenuPhase.Starter:
				base.EntityManager.AddComponent<CMenuItemStarter>(entity);
				break;
			case MenuPhase.Main:
				base.EntityManager.AddComponent<CMenuItemMain>(entity);
				break;
			case MenuPhase.Dessert:
				base.EntityManager.AddComponent<CMenuItemDessert>(entity);
				break;
			case MenuPhase.Side:
				base.EntityManager.AddComponent<CMenuItemSide>(entity);
				break;
			}
			foreach (int num in action.Ingredients)
			{
				base.UnlockIngredient(action.MenuItem, num);
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003E50 File Offset: 0x00002050
		private void SpawnCustomer(TutorialSpawnCustomer action)
		{
			Entity entity = base.EntityManager.CreateEntity(new ComponentType[]
			{
				typeof(CCustomerGroup),
				typeof(CPosition),
				typeof(CGroupArrive),
				typeof(CGroupMealPhase),
				typeof(CGroupReward)
			});
			base.EntityManager.SetComponentData<CGroupMealPhase>(entity, new CGroupMealPhase
			{
				Phase = MenuPhase.Main
			});
			OrderingValues @default = OrderingValues.Default;
			@default.SidesModifier = (float)(action.OrderSides ? 999 : 0);
			@default.PreventMess = true;
			PatienceValues default2 = PatienceValues.Default;
			default2.WaitForFood = (float)(action.LowPatience ? 10 : 70);
			base.EntityManager.AddComponentData<CPatience>(entity, new CPatience(PatienceReason.Seating));
			base.EntityManager.AddComponentData<CCustomerSettings>(entity, new CCustomerSettings
			{
				BasePatience = default2,
				Patience = default2,
				BaseOrdering = @default,
				Ordering = @default
			});
			base.EntityManager.AddBuffer<CGroupMember>(entity);
			for (int i = 0; i < action.Count; i++)
			{
				Entity entity2 = this.NewCustomer(entity, action.Position);
				base.EntityManager.GetBuffer<CGroupMember>(entity).Add(entity2);
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003FE8 File Offset: 0x000021E8
		private Entity NewCustomer(Entity group, Vector3 pos)
		{
			Entity entity = base.EntityManager.CreateEntity();
			base.EntityManager.AddComponentData<CCustomer>(entity, new CCustomer
			{
				Scale = 1f,
				Speed = 1f
			});
			base.EntityManager.AddComponentData<CCustomerState>(entity, new CCustomerState
			{
				CurrentState = CCustomerState.State.Normal
			});
			base.EntityManager.AddComponentData<CBelongsToGroup>(entity, new CBelongsToGroup
			{
				Group = group
			});
			base.EntityManager.AddComponentData<CPosition>(entity, new CPosition(pos));
			base.EntityManager.AddComponentData<CRequiresView>(entity, new CRequiresView
			{
				Type = ViewType.Customer,
				PhysicsDriven = true
			});
			return entity;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000040BC File Offset: 0x000022BC
		private bool IsConditionMet(TutorialCondition condition)
		{
			HasAnyCondition hasAnyCondition = condition as HasAnyCondition;
			if (hasAnyCondition != null)
			{
				return this.HasAny(hasAnyCondition.Item) != hasAnyCondition.Invert;
			}
			IsUndergoingProcess isUndergoingProcess = condition as IsUndergoingProcess;
			if (isUndergoingProcess != null)
			{
				return this.UndergoingProcess(isUndergoingProcess.Process) != isUndergoingProcess.Invert;
			}
			if (condition is Always)
			{
				return true;
			}
			GroupStage groupStage = condition as GroupStage;
			if (groupStage != null)
			{
				return this.IsInStage(groupStage.Stage) != groupStage.Invert;
			}
			TableState tableState = condition as TableState;
			if (tableState != null)
			{
				return this.TableState(tableState.State) != tableState.Invert;
			}
			HasMess hasMess = condition as HasMess;
			if (hasMess != null)
			{
				return this.HasMess() != hasMess.Invert;
			}
			PressButton pressButton = condition as PressButton;
			if (pressButton == null)
			{
				HasFire hasFire = condition as HasFire;
				return hasFire == null || this.HasFire() != hasFire.Invert;
			}
			return this.CheckButton() != pressButton.Invert;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000041C8 File Offset: 0x000023C8
		private bool HasAny(int id)
		{
			bool flag;
			using (NativeArray<CItem> nativeArray = base.GetEntityQuery(new ComponentType[] { typeof(CItem) }).ToComponentDataArray<CItem>(Allocator.Temp))
			{
				using (NativeArray<CItem>.Enumerator enumerator = nativeArray.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.ID == id)
						{
							return true;
						}
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004268 File Offset: 0x00002468
		private bool HasFire()
		{
			return !base.GetEntityQuery(new ComponentType[] { typeof(CIsOnFire) }).IsEmpty;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000042A4 File Offset: 0x000024A4
		private bool UndergoingProcess(int id)
		{
			bool flag;
			using (NativeArray<CItemUndergoingProcess> nativeArray = base.GetEntityQuery(new ComponentType[] { typeof(CItemUndergoingProcess) }).ToComponentDataArray<CItemUndergoingProcess>(Allocator.Temp))
			{
				using (NativeArray<CCompletedProcess> nativeArray2 = base.GetEntityQuery(new ComponentType[] { typeof(CCompletedProcess) }).ToComponentDataArray<CCompletedProcess>(Allocator.Temp))
				{
					using (NativeArray<CItemUndergoingProcess>.Enumerator enumerator = nativeArray.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Process == id)
							{
								return true;
							}
						}
					}
					using (NativeArray<CCompletedProcess>.Enumerator enumerator2 = nativeArray2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.Process == id)
							{
								return true;
							}
						}
					}
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000043D0 File Offset: 0x000025D0
		private bool IsInStage(Type stage)
		{
			bool flag;
			using (NativeArray<Entity> nativeArray = base.GetEntityQuery(new ComponentType[] { typeof(CCustomerGroup) }).ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					if (base.EntityManager.HasComponent(entity, stage))
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004484 File Offset: 0x00002684
		private bool TableState(Type stage)
		{
			bool flag;
			using (NativeArray<Entity> nativeArray = base.GetEntityQuery(new ComponentType[] { typeof(CTableSet) }).ToEntityArray(Allocator.Temp))
			{
				foreach (Entity entity in nativeArray)
				{
					if (base.EntityManager.HasComponent(entity, stage))
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004538 File Offset: 0x00002738
		private bool HasMess()
		{
			return !base.GetEntityQuery(new ComponentType[] { typeof(CStackableMess) }).IsEmpty;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004574 File Offset: 0x00002774
		private bool CheckButton()
		{
			foreach (CInputData cinputData in base.GetEntityQuery(new ComponentType[] { typeof(CInputData) }).ToComponentDataArray<CInputData>(Allocator.Temp))
			{
				if (!cinputData.IsCaptured && cinputData.State.SecondaryAction1 == ButtonState.Pressed)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004608 File Offset: 0x00002808
		protected override void Initialise()
		{
			Vector3 vector = new Vector3(2f, 0f, -1f);
			this.Stages = new Dictionary<TutorialStage, TutorialStageData>
			{
				{
					TutorialStage.Skip,
					new TutorialStageData().Add(Add.Appliance(AssetReference.InfiniteBin, new Vector3(-4f, 0f, 0f), Vector3.forward)).Add(Add.Appliance(AssetReference.TutorialHob, new Vector3(-3f, 0f, 2f), Vector3.forward)).Add(Add.Appliance(AssetReference.Counter, new Vector3(-2f, 0f, 2f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-3f, 0f, -1f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-2f, 0f, -1f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-1f, 0f, -1f), Vector3.forward))
						.Add(Add.Provider(AssetReference.TutorialFishIngredient, new Vector3(-1f, 0f, 2f), Vector3.forward))
						.Add(Add.Provider(AssetReference.TutorialPlateIngredient, new Vector3(0f, 0f, 2f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Sink, new Vector3(1f, 0f, 2f), Vector3.forward))
						.Add(Add.Table(vector, Vector3.right))
						.Add(Add.Main(AssetReference.TutorialPlatedFish, new int[]
						{
							AssetReference.TutorialCookedFish,
							AssetReference.TutorialPlateIngredient
						}))
						.Add(Add.Side(AssetReference.TutorialCookedChipsIngredient, new int[] { AssetReference.TutorialCookedChipsIngredient }))
						.Add(Add.Provider(AssetReference.TutorialPotatoIngredient, new Vector3(2f, 0f, 2f), Vector3.forward))
						.When(TutorialStage.SpawnMash, Is.Always, false)
				},
				{
					TutorialStage.Setup,
					new TutorialStageData().Add(Add.Appliance(AssetReference.InfiniteBin, new Vector3(-4f, 0f, 0f), Vector3.forward)).Add(Add.Appliance(AssetReference.TutorialHob, new Vector3(-3f, 0f, 2f), Vector3.forward)).Add(Add.Appliance(AssetReference.Counter, new Vector3(-2f, 0f, 2f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-3f, 0f, -1f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-2f, 0f, -1f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Counter, new Vector3(-1f, 0f, -1f), Vector3.forward))
						.Add(Add.Provider(AssetReference.TutorialFishIngredient, new Vector3(-1f, 0f, 2f), Vector3.forward))
						.Add(Add.Provider(AssetReference.TutorialPlateIngredient, new Vector3(0f, 0f, 2f), Vector3.forward))
						.Add(Add.Appliance(AssetReference.Sink, new Vector3(1f, 0f, 2f), Vector3.forward))
						.When(TutorialStage.PickUpFish, Is.Always, false)
				},
				{
					TutorialStage.PickUpFish,
					new TutorialStageData().Add(Hint.Above(new Vector3(-1f, 0f, 2f), TutorialMessage.PickUpFish, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.CookFish, Is.HasAny(AssetReference.TutorialFishIngredient), false)
				},
				{
					TutorialStage.CookFish,
					new TutorialStageData().Add(Hint.Above(new Vector3(-3f, 0f, 2f), TutorialMessage.CookFish, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.WaitFishCook, Is.Process(AssetReference.TutorialCook), false).Not(TutorialStage.PickUpFish, Is.HasAny(AssetReference.TutorialFishIngredient))
				},
				{
					TutorialStage.WaitFishCook,
					new TutorialStageData().Add(Hint.Above(new Vector3(-3f, 0f, 2f), TutorialMessage.WaitFishCook, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.PlateFish, Is.HasAny(AssetReference.TutorialCookedFish), false).Not(TutorialStage.CookFish, Is.Process(AssetReference.TutorialCook))
				},
				{
					TutorialStage.PlateFish,
					new TutorialStageData().Add(Hint.Above(new Vector3(0f, 0f, 2f), TutorialMessage.PlateFish, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.SpawnTable, Is.HasAny(AssetReference.TutorialPlatedFish), false).Not(TutorialStage.CookFish, Is.HasAny(AssetReference.TutorialCookedFish))
				},
				{
					TutorialStage.SpawnTable,
					new TutorialStageData().Add(Add.Main(AssetReference.TutorialPlatedFish, new int[]
					{
						AssetReference.TutorialCookedFish,
						AssetReference.TutorialPlateIngredient
					})).Add(Add.Table(vector, Vector3.right)).When(TutorialStage.SpawnCustomer, Is.Always, false)
				},
				{
					TutorialStage.SpawnCustomer,
					new TutorialStageData().Add(Add.Customer(new Vector3(12f, 0f, 0f), 1, false, false)).When(TutorialStage.TakeCustomerOrder, Is.Always, false)
				},
				{
					TutorialStage.TakeCustomerOrder,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.TakeCustomerOrder, Button.Interact2, InputPromptAnimation.Press)).When(TutorialStage.DeliverFish, Is.InStage<CGroupAwaitingOrder>(), false).When(TutorialStage.SpawnCustomer, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.DeliverFish,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.DeliverFish, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.PickUpDish, Is.InStage<CGroupEating>(), false).When(TutorialStage.SpawnCustomer, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.PickUpDish,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.PickUpDirtyDish, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.WashDish, Is.InState<CTableReadyForCustomers>(), false)
				},
				{
					TutorialStage.WashDish,
					new TutorialStageData().Add(Hint.Above(new Vector3(1f, 0f, 2f), TutorialMessage.WashDirtyDish, Button.Interact2, InputPromptAnimation.Hold)).Not(TutorialStage.SpawnPotato, Is.HasAny(AssetReference.TutorialPlateDirtyIngredient))
				},
				{
					TutorialStage.SpawnPotato,
					new TutorialStageData().Add(Add.Side(AssetReference.TutorialCookedChipsIngredient, new int[] { AssetReference.TutorialCookedChipsIngredient })).Add(Add.Provider(AssetReference.TutorialPotatoIngredient, new Vector3(2f, 0f, 2f), Vector3.forward)).When(TutorialStage.PickUpPotato, Is.Always, false)
				},
				{
					TutorialStage.PickUpPotato,
					new TutorialStageData().Add(Hint.Below(new Vector3(2f, 0f, 2f), TutorialMessage.PickUpPotato, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.ChopPotato, Is.HasAny(AssetReference.TutorialPotatoIngredient), false)
				},
				{
					TutorialStage.ChopPotato,
					new TutorialStageData().Add(Hint.Below(new Vector3(-2f, 0f, -1f), TutorialMessage.ChopPotato, Button.Interact2, InputPromptAnimation.Hold)).When(TutorialStage.CookPotato, Is.HasAny(AssetReference.TutorialRawChipsIngredient), false).Not(TutorialStage.PickUpPotato, Is.HasAny(AssetReference.TutorialPotatoIngredient))
				},
				{
					TutorialStage.CookPotato,
					new TutorialStageData().Add(Hint.Above(new Vector3(-3f, 0f, 2f), TutorialMessage.CookPotato, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.SpawnCustomerSide, Is.HasAny(AssetReference.TutorialCookedChipsIngredient), false).Not(TutorialStage.ChopPotato, Is.HasAny(AssetReference.TutorialRawChipsIngredient))
				},
				{
					TutorialStage.SpawnCustomerSide,
					new TutorialStageData().Add(Add.Customer(new Vector3(12f, 0f, 0f), 1, true, false)).When(TutorialStage.TakeCustomerOrderSide, Is.Always, false)
				},
				{
					TutorialStage.TakeCustomerOrderSide,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.TakeCustomerOrder, Button.Interact2, InputPromptAnimation.Press)).When(TutorialStage.DeliverSide, Is.InStage<CGroupAwaitingOrder>(), false).When(TutorialStage.SpawnCustomerSide, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.DeliverSide,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.DeliverSide, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.SpawnMess, Is.InStage<CGroupEating>(), false).When(TutorialStage.SpawnCustomerSide, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.SpawnMess,
					new TutorialStageData().Add(Add.Appliance(AssetReference.CustomerMess, vector + new Vector3(0f, 0f, -1f), Vector3.left)).When(TutorialStage.PickUpDishMess, Is.Always, false)
				},
				{
					TutorialStage.PickUpDishMess,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.PickUpDirtyDish, Button.Interact1, InputPromptAnimation.Press)).When(TutorialStage.WashDishMess, Is.InState<CTableReadyForCustomers>(), false)
				},
				{
					TutorialStage.WashDishMess,
					new TutorialStageData().Add(Hint.Above(new Vector3(1f, 0f, 2f), TutorialMessage.WashDirtyDish, Button.Interact2, InputPromptAnimation.Hold)).Not(TutorialStage.CleanMess, Is.HasAny(AssetReference.TutorialPlateDirtyIngredient))
				},
				{
					TutorialStage.CleanMess,
					new TutorialStageData().Add(Hint.Below(vector + new Vector3(0f, 0f, -1f), TutorialMessage.CleanMess, Button.Interact2, InputPromptAnimation.Hold)).Not(TutorialStage.SpawnCustomerPair, Is.Mess)
				},
				{
					TutorialStage.SpawnCustomerPair,
					new TutorialStageData().Add(Add.Customer(new Vector3(12f, 0f, 0f), 2, false, false)).When(TutorialStage.TakeCustomerOrderPair, Is.Always, false)
				},
				{
					TutorialStage.TakeCustomerOrderPair,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.TakePairOrder, Button.Interact2, InputPromptAnimation.Press)).When(TutorialStage.DeliverPair, Is.InStage<CGroupAwaitingOrder>(), false).When(TutorialStage.SpawnCustomerPair, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.DeliverPair,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.DeliverPair, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.PairEating, Is.InStage<CGroupEating>(), false).When(TutorialStage.SpawnCustomerPair, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.PairEating,
					new TutorialStageData().Not(TutorialStage.CleanTables, Is.Always)
				},
				{
					TutorialStage.CleanTables,
					new TutorialStageData().Add(Do.Clean).When(TutorialStage.SpawnCustomerImpatient, Is.InState<CTableReadyForCustomers>(), false).Not(TutorialStage.PairEating, Is.InState<CTableReadyForCustomers>())
				},
				{
					TutorialStage.SpawnCustomerImpatient,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.AimOfGame, Button.None, InputPromptAnimation.Attention)).Add(Add.Customer(new Vector3(12f, 0f, 0f), 1, false, true)).When(TutorialStage.TakeCustomerOrderImpatient, Is.InStage<CGroupChoosingOrder>(), false)
				},
				{
					TutorialStage.TakeCustomerOrderImpatient,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.TakeImpatientOrder, Button.Interact2, InputPromptAnimation.Press)).When(TutorialStage.DeliverImpatient, Is.InStage<CGroupAwaitingOrder>(), false).When(TutorialStage.SpawnCustomerImpatient, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.DeliverImpatient,
					new TutorialStageData().Add(Hint.Below(vector, TutorialMessage.DeliverImpatient, Button.None, InputPromptAnimation.Attention)).When(TutorialStage.SpawnMash, Is.InStage<CGroupEating>(), false).When(TutorialStage.SpawnCustomerImpatient, Is.InStage<CGroupStartLeaving>(), false)
				},
				{
					TutorialStage.SpawnMash,
					new TutorialStageData().Add(Add.Item(AssetReference.TutorialMashPot, new Vector3(-3f, 0f, -1f))).Not(TutorialStage.Splittable, Is.Always)
				},
				{
					TutorialStage.Splittable,
					new TutorialStageData().Add(Hint.Above(new Vector3(-3f, 0f, -1f), TutorialMessage.Splittable, Button.Interact2, InputPromptAnimation.Hold)).When(TutorialStage.Fire, Is.HasAny(AssetReference.TutorialMashPortion), false).Not(TutorialStage.SpawnMash, Is.HasAny(AssetReference.TutorialMashPot))
				},
				{
					TutorialStage.Fire,
					new TutorialStageData().Add(Add.Fire(new Vector3(-3f, 0f, 2f))).Add(Hint.Above(new Vector3(-3f, 0f, 2f), TutorialMessage.Fire, Button.Interact2, InputPromptAnimation.Hold)).Not(TutorialStage.TipRedecorate, Is.OnFire)
				},
				{
					TutorialStage.TipRedecorate,
					new TutorialStageData().Add(Hint.Above(new Vector3(0f, 0f, -1f), TutorialMessage.Redecorate, Button.Interact3, InputPromptAnimation.Attention)).When(TutorialStage.TipProgression, Is.PressButton, false)
				},
				{
					TutorialStage.TipProgression,
					new TutorialStageData().Add(Hint.Above(new Vector3(0f, 0f, -1f), TutorialMessage.Progression, Button.Interact3, InputPromptAnimation.Attention)).When(TutorialStage.TipLosing, Is.PressButton, false)
				},
				{
					TutorialStage.TipLosing,
					new TutorialStageData().Add(Hint.Above(new Vector3(0f, 0f, -1f), TutorialMessage.Losing, Button.Interact3, InputPromptAnimation.Attention)).When(TutorialStage.Finish, Is.PressButton, false)
				},
				{
					TutorialStage.Finish,
					new TutorialStageData().Add(Hint.Above(new Vector3(0f, 0f, -1f), TutorialMessage.Congratulations, Button.Interact3, InputPromptAnimation.Attention)).When(TutorialStage.Completed, Is.PressButton, false)
				}
			};
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005288 File Offset: 0x00003488
		protected override void OnUpdate()
		{
			STutorialSystemMarker stutorialSystemMarker;
			if (!base.TryGetSingleton<STutorialSystemMarker>(out stutorialSystemMarker))
			{
				return;
			}
			TutorialStage stage = stutorialSystemMarker.Stage;
			if (stage == TutorialStage.Completed)
			{
				base.World.Add<CRequestQuitEvent>();
				return;
			}
			TutorialStageData tutorialStageData;
			if (!this.Stages.TryGetValue(stage, out tutorialStageData))
			{
				this._SingletonEntityQuery_STutorialSystemMarker_2.SetSingleton<STutorialSystemMarker>(new STutorialSystemMarker
				{
					Stage = this.FirstStage
				});
				base.World.Add<STutorialStageRequireSetup>();
				tutorialStageData = this.Stages[this.FirstStage];
			}
			if (base.HasSingleton<STutorialStageRequireSetup>())
			{
				foreach (TutorialHint tutorialHint in tutorialStageData.Hints)
				{
					this.AddHint(tutorialHint);
				}
				foreach (TutorialAction tutorialAction in tutorialStageData.Actions)
				{
					this.PerformAction(tutorialAction);
				}
				base.EntityManager.DestroyEntity(this._SingletonEntityQuery_STutorialStageRequireSetup_3.GetSingletonEntity());
			}
			foreach (TutorialCondition tutorialCondition in tutorialStageData.Transitions)
			{
				if (this.IsConditionMet(tutorialCondition))
				{
					base.MoveToStage(tutorialCondition.LeadsTo);
					break;
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000054B8 File Offset: 0x000036B8
		private void AddHint(TutorialHint hint)
		{
			base.CreatePopup(hint.Location, hint.Message, hint.ButtonPrompt, hint.Animation);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000054E8 File Offset: 0x000036E8
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
			this._SingletonEntityQuery_STutorialSystemMarker_2 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadWrite<STutorialSystemMarker>() });
			this._SingletonEntityQuery_STutorialStageRequireSetup_3 = base.GetEntityQuery(new ComponentType[] { ComponentType.ReadOnly<STutorialStageRequireSetup>() });
		}

		// Token: 0x04000037 RID: 55
		public Dictionary<TutorialStage, TutorialStageData> Stages;

		// Token: 0x04000038 RID: 56
		public TutorialStage FirstStage = TutorialStage.Setup;

		// Token: 0x04000039 RID: 57
		private EntityQuery _SingletonEntityQuery_STutorialSystemMarker_2;

		// Token: 0x0400003A RID: 58
		[ReadOnly]
		private EntityQuery _SingletonEntityQuery_STutorialStageRequireSetup_3;
	}
}
