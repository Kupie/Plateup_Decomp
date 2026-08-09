using System;
using KitchenData;
using UnityEngine;
using XNode;

namespace KitchenEditor
{
	// Token: 0x02000012 RID: 18
	[CreateAssetMenu(fileName = "ResearchGraph", menuName = "Kitchen/Graphs/Research Graph")]
	public class ResearchGraph : NodeGraph
	{
		// Token: 0x06000018 RID: 24 RVA: 0x000024BC File Offset: 0x000006BC
		public void AddData(IGameDataObjectMap map)
		{
			foreach (Node node in this.nodes)
			{
				ResearchNode researchNode = node as ResearchNode;
				if (researchNode != null)
				{
					Research research = (Research)map.Get<GameDataObject>(researchNode.RefersTo);
					foreach (NodePort nodePort in researchNode.GetOutputPort("LeadsTo").GetConnections())
					{
						Node node2 = nodePort.node;
						if (node2.GetInputPort("UnlockedBy") == nodePort)
						{
							ResearchNode researchNode2 = node2 as ResearchNode;
							if (researchNode2 != null)
							{
								Research research2 = map.Get<GameDataObject>(researchNode2.RefersTo) as Research;
								if (research2 != null)
								{
									research.EnablesResearchOf.Add(research2);
									research2.RequiresForResearch.Add(research);
								}
							}
						}
					}
				}
			}
		}
	}
}
