using System;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x02000619 RID: 1561
	public class SpacerElement : Element
	{
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x0004F16C File Offset: 0x0004D36C
		public override Bounds BoundingBox
		{
			get
			{
				return new Bounds
				{
					center = ((this != null) ? base.transform.localPosition : Vector3.zero),
					size = new Vector3(this.Size, this.Size, 0f)
				};
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x00002676 File Offset: 0x00000876
		public override bool IsSelectable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400104E RID: 4174
		public float Size = 0.2f;
	}
}
