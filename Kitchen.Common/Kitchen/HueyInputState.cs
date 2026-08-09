using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020003CB RID: 971
	public struct HueyInputState
	{
		// Token: 0x040009AC RID: 2476
		[Key(1)]
		public ButtonState InteractAction;

		// Token: 0x040009AD RID: 2477
		[Key(2)]
		public ButtonState GrabAction;

		// Token: 0x040009AE RID: 2478
		[Key(3)]
		public ButtonState SecondaryAction1;

		// Token: 0x040009AF RID: 2479
		[Key(4)]
		public ButtonState SecondaryAction2;

		// Token: 0x040009B0 RID: 2480
		[Key(5)]
		public SerializableVector2 SerializableMovement;

		// Token: 0x040009B1 RID: 2481
		[Key(6)]
		public ButtonState StopMoving;

		// Token: 0x040009B2 RID: 2482
		[Key(7)]
		public ButtonState MenuTrigger;

		// Token: 0x040009B3 RID: 2483
		[Key(8)]
		public ButtonState MenuUp;

		// Token: 0x040009B4 RID: 2484
		[Key(9)]
		public ButtonState MenuDown;

		// Token: 0x040009B5 RID: 2485
		[Key(10)]
		public ButtonState MenuLeft;

		// Token: 0x040009B6 RID: 2486
		[Key(11)]
		public ButtonState MenuRight;

		// Token: 0x040009B7 RID: 2487
		[Key(12)]
		public ButtonState MenuSelect;

		// Token: 0x040009B8 RID: 2488
		[Key(13)]
		public ButtonState MenuCancel;

		// Token: 0x040009B9 RID: 2489
		[Key(14)]
		public GameStateRequest Request;
	}
}
