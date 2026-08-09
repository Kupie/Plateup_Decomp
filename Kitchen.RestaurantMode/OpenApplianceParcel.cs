using System;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020001A9 RID: 425
	public class OpenApplianceParcel : ApplianceInteractionSystem
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0000F560 File Offset: 0x0000D760
		protected override bool AllowActOrGrab
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001A6A7 File Offset: 0x000188A7
		protected override bool IsPossible(ref InteractionData data)
		{
			return base.Require<CLetterAppliance>(data.Target, out this.Letter) && base.Require<CPosition>(data.Target, out this.Position);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001A6D8 File Offset: 0x000188D8
		protected override void Perform(ref InteractionData data)
		{
			Entity entity = data.Context.CreateEntity();
			data.Context.Set<CCreateAppliance>(entity, new CCreateAppliance
			{
				ID = this.Letter.ApplianceID
			});
			data.Context.Set<CPosition>(entity, new CPosition(this.Position));
			data.Context.TransferOrSkip<CModifiers>(data.Target, entity);
			data.Context.TransferOrSkip<CPlant>(data.Target, entity);
			data.Context.Destroy(data.Target);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00009A8B File Offset: 0x00007C8B
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x0400042A RID: 1066
		private CLetterAppliance Letter;

		// Token: 0x0400042B RID: 1067
		private CPosition Position;
	}
}
