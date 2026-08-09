using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using XNode;

namespace Kitchen.Layouts.Modules
{
	// Token: 0x02000034 RID: 52
	[Node.CreateNodeMenuAttribute("Split Line")]
	public class SplitLine : LayoutModule
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00005630 File Offset: 0x00003830
		public override void ActOn(LayoutBlueprint blueprint)
		{
			for (int i = 0; i <= this.Count; i++)
			{
				this.PerformSplit(blueprint, this.IsRow, this.Position);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005664 File Offset: 0x00003864
		private void PerformSplit(LayoutBlueprint blueprint, bool is_row, int index)
		{
			SplitLine.<>c__DisplayClass4_0 CS$<>8__locals1;
			CS$<>8__locals1.is_row = is_row;
			CS$<>8__locals1.index = index;
			Dictionary<LayoutPosition, Room> dictionary = new Dictionary<LayoutPosition, Room>();
			foreach (KeyValuePair<LayoutPosition, Room> keyValuePair in blueprint.Tiles)
			{
				LayoutPosition layoutPosition = SplitLine.<PerformSplit>g__remap|4_0(keyValuePair.Key, ref CS$<>8__locals1);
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

		// Token: 0x060000B6 RID: 182 RVA: 0x0000575C File Offset: 0x0000395C
		[CompilerGenerated]
		internal static LayoutPosition <PerformSplit>g__remap|4_0(LayoutPosition prev, ref SplitLine.<>c__DisplayClass4_0 A_1)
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

		// Token: 0x04000076 RID: 118
		public int Position;

		// Token: 0x04000077 RID: 119
		public int Count;

		// Token: 0x04000078 RID: 120
		public bool IsRow;
	}
}
