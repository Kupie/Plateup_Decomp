using System;
using System.Collections.Generic;

namespace Kitchen
{
	// Token: 0x020004DD RID: 1245
	public class BridgeSearchGraph
	{
		// Token: 0x06000E6A RID: 3690 RVA: 0x0003DFD0 File Offset: 0x0003C1D0
		public BridgeSearchGraph(int v)
		{
			this.V = v;
			this.adj = new List<int>[v];
			for (int i = 0; i < v; i++)
			{
				this.adj[i] = new List<int>();
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0003E00F File Offset: 0x0003C20F
		public void addEdge(int v, int w)
		{
			this.adj[v].Add(w);
			this.adj[w].Add(v);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0003E030 File Offset: 0x0003C230
		private void APUtil(int u, bool[] visited, int[] disc, int[] low, int[] parent, bool[] ap)
		{
			int num = 0;
			visited[u] = true;
			int num2 = this.time + 1;
			this.time = num2;
			disc[u] = (low[u] = num2);
			foreach (int num3 in this.adj[u])
			{
				if (!visited[num3])
				{
					num++;
					parent[num3] = u;
					this.APUtil(num3, visited, disc, low, parent, ap);
					low[u] = Math.Min(low[u], low[num3]);
					if (parent[u] == BridgeSearchGraph.NIL && num > 1)
					{
						ap[u] = true;
					}
					if (parent[u] != BridgeSearchGraph.NIL && low[num3] >= disc[u])
					{
						ap[u] = true;
					}
				}
				else if (num3 != parent[u])
				{
					low[u] = Math.Min(low[u], disc[num3]);
				}
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0003E118 File Offset: 0x0003C318
		public bool[] FindBridges()
		{
			bool[] array = new bool[this.V];
			int[] array2 = new int[this.V];
			int[] array3 = new int[this.V];
			int[] array4 = new int[this.V];
			bool[] array5 = new bool[this.V];
			for (int i = 0; i < this.V; i++)
			{
				array4[i] = BridgeSearchGraph.NIL;
				array[i] = false;
				array5[i] = false;
			}
			for (int j = 0; j < this.V; j++)
			{
				if (!array[j])
				{
					this.APUtil(j, array, array2, array3, array4, array5);
				}
			}
			return array5;
		}

		// Token: 0x04000C6F RID: 3183
		private int V;

		// Token: 0x04000C70 RID: 3184
		private List<int>[] adj;

		// Token: 0x04000C71 RID: 3185
		private int time;

		// Token: 0x04000C72 RID: 3186
		private static readonly int NIL = -1;
	}
}
