using System;
using KitchenData;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020005A5 RID: 1445
	public struct CDishSourceCabinet : IApplianceProperty, IAttachableProperty, IComponentData, IPlayerSpecificUISource
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00044D5D File Offset: 0x00042F5D
		Vector3 IPlayerSpecificUISource.DrawLocation
		{
			get
			{
				return this.DrawLocation;
			}
		}

		// Token: 0x04000F8C RID: 3980
		public Vector3 DrawLocation;
	}
}
