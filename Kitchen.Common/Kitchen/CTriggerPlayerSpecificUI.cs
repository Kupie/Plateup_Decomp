using System;
using KitchenData;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x0200003D RID: 61
	public struct CTriggerPlayerSpecificUI : IApplianceProperty, IAttachableProperty, IComponentData
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public CTriggerPlayerSpecificUI Reset()
		{
			return new CTriggerPlayerSpecificUI
			{
				IsTriggered = false,
				TriggerEntity = default(Entity),
				UseGrab = this.UseGrab
			};
		}

		// Token: 0x04000042 RID: 66
		public bool IsTriggered;

		// Token: 0x04000043 RID: 67
		public Entity TriggerEntity;

		// Token: 0x04000044 RID: 68
		public bool UseGrab;
	}
}
