using System;

namespace Kitchen
{
	// Token: 0x020001AB RID: 427
	public class OpenLetter : ApplianceInteractionSystem
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001A8B4 File Offset: 0x00018AB4
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CLetterBlueprint>(data.Target, out this.Letter) && base.Require<CPosition>(data.Target, out this.Position);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001A8E3 File Offset: 0x00018AE3
		protected override void Perform(ref InteractionData data)
		{
			PostHelpers.OpenBlueprintLetter(data.Context, data.Target);
			data.Context.Destroy(data.Target);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400042E RID: 1070
		private CLetterBlueprint Letter;

		// Token: 0x0400042F RID: 1071
		private CPosition Position;
	}
}
