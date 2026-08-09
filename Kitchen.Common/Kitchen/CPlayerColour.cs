using System;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x020003C6 RID: 966
	public struct CPlayerColour : IComponentData
	{
		// Token: 0x06000ACA RID: 2762 RVA: 0x0002F61E File Offset: 0x0002D81E
		public static implicit operator Color(CPlayerColour c)
		{
			return c.Color;
		}

		// Token: 0x040009A7 RID: 2471
		public Color Color;
	}
}
