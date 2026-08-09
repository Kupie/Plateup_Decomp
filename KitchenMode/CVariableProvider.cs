using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200007E RID: 126
	public struct CVariableProvider : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000065AC File Offset: 0x000047AC
		public int Provide
		{
			get
			{
				int num;
				switch (this.Current)
				{
				case 0:
					num = this.Provide1;
					break;
				case 1:
					num = this.Provide2;
					break;
				case 2:
					num = this.Provide3;
					break;
				default:
					num = this.Provide1;
					break;
				}
				return num;
			}
		}

		// Token: 0x040000F0 RID: 240
		public int Current;

		// Token: 0x040000F1 RID: 241
		public int Provide1;

		// Token: 0x040000F2 RID: 242
		public int Provide2;

		// Token: 0x040000F3 RID: 243
		public int Provide3;
	}
}
