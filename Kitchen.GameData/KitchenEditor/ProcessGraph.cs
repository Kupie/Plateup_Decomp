using System;
using System.Collections.Generic;
using KitchenData;
using KitchenEditor.Reference;
using UnityEngine;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000010 RID: 16
	[CreateAssetMenu(fileName = "ProcessGraph", menuName = "Kitchen/Graphs/Process Graph")]
	public class ProcessGraph : NodeGraph
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002288 File Offset: 0x00000488
		public void AddData(IGameDataObjectMap map)
		{
			foreach (Node node in this.nodes)
			{
				ItemReferenceNode itemReferenceNode = node as ItemReferenceNode;
				if (itemReferenceNode != null)
				{
					try
					{
						Item item = map.Get<Item>(itemReferenceNode.Item);
						foreach (NodePort nodePort in itemReferenceNode.GetPort("Item").GetConnections())
						{
							ApplyProcessNode applyProcessNode = nodePort.node as ApplyProcessNode;
							if (applyProcessNode != null)
							{
								item.DerivedProcesses.Add(applyProcessNode.Build(map));
							}
						}
					}
					catch (KeyNotFoundException)
					{
						Debug.LogError("Failed to look up " + itemReferenceNode.Item.name);
						throw;
					}
				}
				ItemGroupReferenceNode itemGroupReferenceNode = node as ItemGroupReferenceNode;
				if (itemGroupReferenceNode != null)
				{
					ItemGroup itemGroup = map.Get<ItemGroup>(itemGroupReferenceNode.Item);
					foreach (NodePort nodePort2 in itemGroupReferenceNode.GetPort("Item").GetConnections())
					{
						ApplyProcessNode applyProcessNode2 = nodePort2.node as ApplyProcessNode;
						if (applyProcessNode2 != null)
						{
							itemGroup.DerivedProcesses.Add(applyProcessNode2.Build(map));
						}
					}
					foreach (NodePort nodePort3 in itemGroupReferenceNode.GetPort("Sets").GetConnections())
					{
						ItemSetNode itemSetNode = nodePort3.node as ItemSetNode;
						if (itemSetNode != null)
						{
							itemGroup.DerivedSets.Add(itemSetNode.Build(map));
						}
					}
				}
			}
		}
	}
}
