using System;
using Controllers;
using MessagePack;

namespace Kitchen
{
	// Token: 0x020005AE RID: 1454
	[MessagePackObject(false)]
	[Serializable]
	public struct ResponseUpdateCommand : ICommandUpdate
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00048514 File Offset: 0x00046714
		[Key(0)]
		public readonly SourceIdentifier SourceIdentifier { get; }

		// Token: 0x06001165 RID: 4453 RVA: 0x0004851C File Offset: 0x0004671C
		public ResponseUpdateCommand(IResponseData data, Type handle_type, ViewIdentifier view_source_identifier)
		{
			this.Data = data;
			this.HandleType = handle_type;
			this.ViewSourceIdentifier = view_source_identifier;
			this.SourceIdentifier = InputSourceIdentifier.Identifier;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0004853E File Offset: 0x0004673E
		public ResponseUpdateCommand(SourceIdentifier source_id, IResponseData data, Type handle_type, ViewIdentifier view_source_identifier)
		{
			this.Data = data;
			this.HandleType = handle_type;
			this.ViewSourceIdentifier = view_source_identifier;
			this.SourceIdentifier = source_id;
		}

		// Token: 0x04000ECF RID: 3791
		[Key(1)]
		public IResponseData Data;

		// Token: 0x04000ED0 RID: 3792
		[Key(2)]
		public Type HandleType;

		// Token: 0x04000ED1 RID: 3793
		[Key(3)]
		public ViewIdentifier ViewSourceIdentifier;
	}
}
