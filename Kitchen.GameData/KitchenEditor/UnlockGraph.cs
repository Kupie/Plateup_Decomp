using System;
using System.Collections.Generic;
using System.Linq;
using KitchenData;
using KitchenEditor.Reference;
using UnityEngine;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000014 RID: 20
	[CreateAssetMenu(fileName = "UnlockGraph", menuName = "Kitchen/Graphs/Unlock Graph")]
	public class UnlockGraph : NodeGraph
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000025D4 File Offset: 0x000007D4
		public void AddData(IGameDataObjectMap map)
		{
			foreach (Node node in this.nodes)
			{
				UnlockReferenceNode unlockReferenceNode = node as UnlockReferenceNode;
				AddMenuItem addMenuItem;
				if (unlockReferenceNode == null)
				{
					addMenuItem = node as AddMenuItem;
					if (addMenuItem == null)
					{
						continue;
					}
				}
				else
				{
					try
					{
						Unlock unlock = map.Get<Unlock>(unlockReferenceNode.Item);
						foreach (NodePort nodePort in unlockReferenceNode.GetOutputPort("Unlocks").GetConnections())
						{
							Node node2 = nodePort.node;
							Dish dish = unlock as Dish;
							if (dish != null)
							{
								AddMenuItem addMenuItem2 = node2 as AddMenuItem;
								if (addMenuItem2 != null && node2.GetInputPort("UnlockedBy") == nodePort)
								{
									dish.UnlocksMenuItems.Add(new Dish.MenuItem
									{
										Item = addMenuItem2.Item,
										Phase = addMenuItem2.Phase,
										Weight = addMenuItem2.Weight,
										DynamicMenuType = addMenuItem2.DynamicMenuType,
										DynamicMenuIngredient = addMenuItem2.DynamicMenuIngredient
									});
								}
							}
						}
						foreach (NodePort nodePort2 in unlockReferenceNode.GetInputPort("Prerequisites").GetConnections())
						{
							if (nodePort2 != null)
							{
								UnlockReferenceNode unlockReferenceNode2 = nodePort2.node as UnlockReferenceNode;
								if (unlockReferenceNode2 != null)
								{
									unlock.Requires.Add(unlockReferenceNode2.Item);
								}
							}
						}
						foreach (NodePort nodePort3 in unlockReferenceNode.GetInputPort("Blockers").GetConnections())
						{
							if (nodePort3 != null)
							{
								UnlockReferenceNode unlockReferenceNode3 = nodePort3.node as UnlockReferenceNode;
								if (unlockReferenceNode3 != null)
								{
									unlock.BlockedBy.Add(unlockReferenceNode3.Item);
								}
							}
						}
						continue;
					}
					catch (Exception ex)
					{
						Debug.LogError("Failed while building " + unlockReferenceNode.name + " in " + base.name);
						Debug.LogError(ex);
						continue;
					}
				}
				List<NodePort> list = node.DynamicInputs.ToList<NodePort>();
				if (list.Count != addMenuItem.IngredientUnlocks.Count)
				{
					Debug.LogWarning(string.Format("{0} has improper number of ingredient unlocks and ports", addMenuItem.Item));
				}
				for (int i = 0; i < list.Count; i++)
				{
					NodePort nodePort4 = list[i];
					Item item = addMenuItem.IngredientUnlocks[i];
					NodePort connection = nodePort4.GetConnection(0);
					UnlockReferenceNode unlockReferenceNode4 = ((connection != null) ? connection.node : null) as UnlockReferenceNode;
					if (unlockReferenceNode4 != null)
					{
						Dish dish2 = unlockReferenceNode4.Item as Dish;
						if (dish2 != null)
						{
							ItemGroup itemGroup = addMenuItem.Item as ItemGroup;
							if (itemGroup != null)
							{
								map.Get<Dish>(dish2).UnlocksIngredients.Add(new Dish.IngredientUnlock
								{
									Ingredient = item,
									MenuItem = itemGroup
								});
							}
						}
					}
				}
			}
		}
	}
}
