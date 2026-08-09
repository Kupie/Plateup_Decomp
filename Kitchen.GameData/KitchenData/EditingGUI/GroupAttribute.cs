using System;
using Sirenix.OdinInspector;

namespace KitchenData.EditingGUI
{
	// Token: 0x02000112 RID: 274
	public class GroupAttribute : FoldoutGroupAttribute
	{
		// Token: 0x060002F3 RID: 755 RVA: 0x0000BFE2 File Offset: 0x0000A1E2
		public GroupAttribute(string group_name)
			: base(group_name, true, 0f)
		{
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000C012 File Offset: 0x0000A212
		public GroupAttribute(string group_name, float order)
			: base(group_name, true, order)
		{
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000C03E File Offset: 0x0000A23E
		public GroupAttribute(string group_name, bool expanded, float order = 0f)
			: base(group_name, expanded, order)
		{
		}

		// Token: 0x040004CA RID: 1226
		public float PixelsPaddingTop = 8f;

		// Token: 0x040004CB RID: 1227
		public float PixelsPaddingBottom = 8f;

		// Token: 0x040004CC RID: 1228
		public float PixelsPaddingBetween = 2f;
	}
}
