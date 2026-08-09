using System;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000352 RID: 850
	public class ChangeColour : InteractionSystem
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x000031ED File Offset: 0x000013ED
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0002C52C File Offset: 0x0002A72C
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.HasComponent<CColourSelector>(data.Target) && (!base.HasComponent<COwnedByPlayer>(data.Target) || !(base.GetComponent<COwnedByPlayer>(data.Target).Player != data.Interactor)) && base.Require<CPlayerColour>(data.Interactor, out this.Colour);
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0002C590 File Offset: 0x0002A790
		protected override void Perform(ref InteractionData data)
		{
			int num = ((data.Attempt.Type == InteractionType.Act) ? 1 : (-1));
			float num2;
			float num3;
			float num4;
			Color.RGBToHSV(this.Colour.Color, out num2, out num3, out num4);
			this.Colour.Color = Color.HSVToRGB(num2 + 0.05f * (float)num, num3, num4);
			data.Context.Set<CPlayerColour>(data.Interactor, this.Colour);
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000032C7 File Offset: 0x000014C7
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x04000904 RID: 2308
		private CPlayerColour Colour;
	}
}
