using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x02000044 RID: 68
	public struct CSettingSelector : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x06000049 RID: 73 RVA: 0x00002E20 File Offset: 0x00001020
		public static int IDFromQuery(EntityQuery q)
		{
			int num = (q.IsEmpty ? 0 : q.First<CSettingSelector>().SettingID);
			if (num == 0)
			{
				num = AssetReference.FixedRunSetting[0];
			}
			return num;
		}

		// Token: 0x04000055 RID: 85
		public int SettingID;
	}
}
