using System;
using MessagePack;

namespace Kitchen
{
	// Token: 0x02000559 RID: 1369
	[MessagePackObject(false)]
	[Serializable]
	public struct CommandUpdate : INetworkData
	{
		// Token: 0x06001037 RID: 4151 RVA: 0x00043CB8 File Offset: 0x00041EB8
		public bool GetRollUp(out MessageIdentifier identifier, out IRollUp roll_up)
		{
			ICommandUpdate command = this.Command;
			if (command is ResponseUpdateCommand)
			{
				ResponseUpdateCommand responseUpdateCommand = (ResponseUpdateCommand)command;
				IRollUp rollUp = responseUpdateCommand.Data as IRollUp;
				if (rollUp != null)
				{
					roll_up = rollUp;
					identifier = new MessageIdentifier
					{
						Identifier = responseUpdateCommand.ViewSourceIdentifier,
						ResponseType = responseUpdateCommand.HandleType
					};
					return true;
				}
			}
			identifier = default(MessageIdentifier);
			roll_up = null;
			return false;
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x00043D24 File Offset: 0x00041F24
		public void SetRollUp(IRollUp roll_up)
		{
			ICommandUpdate command = this.Command;
			if (command is ResponseUpdateCommand)
			{
				ResponseUpdateCommand responseUpdateCommand = (ResponseUpdateCommand)command;
				responseUpdateCommand.Data = (IResponseData)roll_up;
				this.Command = responseUpdateCommand;
			}
		}

		// Token: 0x04000DAC RID: 3500
		[Key(0)]
		public ICommandUpdate Command;
	}
}
