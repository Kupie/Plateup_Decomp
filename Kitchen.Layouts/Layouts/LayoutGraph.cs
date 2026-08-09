using System;
using System.Collections.Generic;
using System.Linq;
using Kitchen.Layouts.Modules;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts
{
	// Token: 0x0200000C RID: 12
	[CreateAssetMenu(fileName = "LayoutGraph", menuName = "Kitchen/Graphs/Layout Graph")]
	public class LayoutGraph : NodeGraph
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002DF4 File Offset: 0x00000FF4
		public LayoutBlueprint Build(int seed = 0)
		{
			if (seed != 0)
			{
				global::UnityEngine.Random.InitState(seed);
			}
			this.Update();
			foreach (Node node in this.nodes)
			{
				Output output = node as Output;
				if (output != null)
				{
					return output.GetResult();
				}
			}
			return null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002E64 File Offset: 0x00001064
		public void Update()
		{
			Queue<Node> queue = new Queue<Node>(this.nodes);
			int num = queue.Count * queue.Count;
			while (queue.Any<Node>() && num-- >= 0)
			{
				Node node = queue.Dequeue();
				Module module = node as Module;
				if (module != null)
				{
					if (module.Parents.Intersect(queue).Any<Node>())
					{
						queue.Enqueue(node);
					}
					else
					{
						module.Update();
					}
				}
			}
			if (num <= 0)
			{
				throw new LayoutFailureException("Failed to update graph");
			}
		}
	}
}
