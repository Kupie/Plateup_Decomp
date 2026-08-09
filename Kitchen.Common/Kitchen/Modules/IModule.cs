using System;
using Controllers;
using UnityEngine;

namespace Kitchen.Modules
{
	// Token: 0x020005E1 RID: 1505
	public interface IModule
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06001201 RID: 4609
		// (set) Token: 0x06001202 RID: 4610
		Vector2 Position { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06001203 RID: 4611
		Bounds BoundingBox { get; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06001204 RID: 4612
		bool IsSelectable { get; }

		// Token: 0x06001205 RID: 4613
		void GainFocus();

		// Token: 0x06001206 RID: 4614
		void LoseFocus();

		// Token: 0x06001207 RID: 4615
		bool HandleInteraction(InputState state);

		// Token: 0x06001208 RID: 4616
		void Destroy();
	}
}
