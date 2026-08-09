using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x0200002C RID: 44
	[Node.CreateNodeMenuAttribute("Random Expand")]
	public class RandomExpand : LayoutModule
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00004C54 File Offset: 0x00002E54
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Bounds bounds = blueprint.GetBounds();
			bounds = blueprint.GetBounds();
			int num = global::UnityEngine.Random.Range(this.MinX, this.MaxX + 1);
			int num2 = global::UnityEngine.Random.Range(this.MinY, this.MaxY + 1);
			for (int i = 0; i < num; i++)
			{
				this.PerformSplit(blueprint, true, global::UnityEngine.Random.Range((int)bounds.min.y, (int)bounds.max.y + i + 1));
			}
			for (int j = 0; j < num2; j++)
			{
				this.PerformSplit(blueprint, false, global::UnityEngine.Random.Range((int)bounds.min.x, (int)bounds.max.x + j + 1));
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004D0C File Offset: 0x00002F0C
		private void PerformSplit(LayoutBlueprint blueprint, bool is_row, int index)
		{
			RandomExpand.<>c__DisplayClass5_0 CS$<>8__locals1;
			CS$<>8__locals1.is_row = is_row;
			CS$<>8__locals1.index = index;
			Dictionary<LayoutPosition, Room> dictionary = new Dictionary<LayoutPosition, Room>();
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in blueprint.Tiles)
			{
				LayoutPosition layoutPosition = RandomExpand.<PerformSplit>g__remap|5_0(keyValuePair.Key, ref CS$<>8__locals1);
				dictionary[layoutPosition] = keyValuePair.Value;
				if (CS$<>8__locals1.is_row && keyValuePair.Key.y == CS$<>8__locals1.index)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
				if (!CS$<>8__locals1.is_row && keyValuePair.Key.x == CS$<>8__locals1.index)
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			blueprint.Tiles = dictionary;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004E04 File Offset: 0x00003004
		[CompilerGenerated]
		internal static LayoutPosition <PerformSplit>g__remap|5_0(LayoutPosition prev, ref RandomExpand.<>c__DisplayClass5_0 A_1)
		{
			if (A_1.is_row && prev.y >= A_1.index)
			{
				return new LayoutPosition(prev.x, prev.y + 1);
			}
			if (!A_1.is_row && prev.x >= A_1.index)
			{
				return new LayoutPosition(prev.x + 1, prev.y);
			}
			return prev;
		}

		// Token: 0x04000063 RID: 99
		public int MinX;

		// Token: 0x04000064 RID: 100
		public int MinY;

		// Token: 0x04000065 RID: 101
		public int MaxX;

		// Token: 0x04000066 RID: 102
		public int MaxY;
	}
}
