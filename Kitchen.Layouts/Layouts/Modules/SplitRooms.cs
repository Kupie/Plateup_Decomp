using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000035 RID: 53
	[Node.CreateNodeMenuAttribute("Split Rooms")]
	public class SplitRooms : LayoutModule
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x000057C0 File Offset: 0x000039C0
		public override void ActOn(LayoutBlueprint blueprint)
		{
			Bounds bounds = blueprint.GetBounds();
			int num = (int)bounds.max.x;
			while ((float)num >= bounds.min.x)
			{
				for (int i = 0; i < this.UniformX; i++)
				{
					this.PerformSplit(blueprint, false, num);
				}
				num--;
			}
			int num2 = (int)bounds.max.y;
			while ((float)num2 >= bounds.min.y)
			{
				for (int j = 0; j < this.UniformY; j++)
				{
					this.PerformSplit(blueprint, true, num2);
				}
				num2--;
			}
			bounds = blueprint.GetBounds();
			for (int k = 0; k < this.RandomX; k++)
			{
				this.PerformSplit(blueprint, true, global::UnityEngine.Random.Range((int)bounds.min.y, (int)bounds.max.y + k + 1));
			}
			for (int l = 0; l < this.RandomY; l++)
			{
				this.PerformSplit(blueprint, false, global::UnityEngine.Random.Range((int)bounds.min.x, (int)bounds.max.x + l + 1));
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000058E0 File Offset: 0x00003AE0
		private void PerformSplit(LayoutBlueprint blueprint, bool is_row, int index)
		{
			SplitRooms.<>c__DisplayClass5_0 CS$<>8__locals1;
			CS$<>8__locals1.is_row = is_row;
			CS$<>8__locals1.index = index;
			Dictionary<LayoutPosition, Room> dictionary = new Dictionary<LayoutPosition, Room>();
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in blueprint.Tiles)
			{
				LayoutPosition layoutPosition = SplitRooms.<PerformSplit>g__remap|5_0(keyValuePair.Key, ref CS$<>8__locals1);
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

		// Token: 0x060000BA RID: 186 RVA: 0x000059D8 File Offset: 0x00003BD8
		[CompilerGenerated]
		internal static LayoutPosition <PerformSplit>g__remap|5_0(LayoutPosition prev, ref SplitRooms.<>c__DisplayClass5_0 A_1)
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

		// Token: 0x04000079 RID: 121
		public int UniformX;

		// Token: 0x0400007A RID: 122
		public int UniformY;

		// Token: 0x0400007B RID: 123
		public int RandomX;

		// Token: 0x0400007C RID: 124
		public int RandomY;
	}
}
