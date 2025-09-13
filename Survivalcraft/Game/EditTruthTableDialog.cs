using System;
using System.Xml.Linq;

namespace Game
{
	// Token: 0x020002B5 RID: 693
	public class EditTruthTableDialog : Dialog
	{
		// Token: 0x0600186A RID: 6250 RVA: 0x000E4A3C File Offset: 0x000E2C3C
		public EditTruthTableDialog(TruthTableData truthTableData, Action<bool> handler)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditTruthTableDialog", null);
			base.LoadContents(this, node);
			this.m_linearPanel = this.Children.Find<Widget>("EditTruthTableDialog.LinearPanel", true);
			this.m_gridPanel = this.Children.Find<Widget>("EditTruthTableDialog.GridPanel", true);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditTruthTableDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditTruthTableDialog.Cancel", true);
			this.m_switchViewButton = this.Children.Find<ButtonWidget>("EditTruthTableDialog.SwitchViewButton", true);
			this.m_linearTextBox = this.Children.Find<TextBoxWidget>("EditTruthTableDialog.LinearText", true);
			for (int i = 0; i < 16; i++)
			{
				this.m_lineCheckboxes[i] = this.Children.Find<CheckboxWidget>("EditTruthTableDialog.Line" + i.ToString(), true);
			}
			this.m_handler = handler;
			this.m_truthTableData = truthTableData;
			this.m_tmpTruthTableData = (TruthTableData)this.m_truthTableData.Copy();
			this.m_linearPanel.IsVisible = false;
			this.m_linearTextBox.TextChanged += delegate(TextBoxWidget <p0>)
			{
				if (!this.m_ignoreTextChanges)
				{
					this.m_tmpTruthTableData = new TruthTableData();
					this.m_tmpTruthTableData.LoadBinaryString(this.m_linearTextBox.Text);
				}
			};
		}

		// Token: 0x0600186B RID: 6251 RVA: 0x000E4B74 File Offset: 0x000E2D74
		public override void Update()
		{
			this.m_ignoreTextChanges = true;
			try
			{
				this.m_linearTextBox.Text = this.m_tmpTruthTableData.SaveBinaryString();
			}
			finally
			{
				this.m_ignoreTextChanges = false;
			}
			for (int i = 0; i < 16; i++)
			{
				if (this.m_lineCheckboxes[i].IsClicked)
				{
					this.m_tmpTruthTableData.Data[i] = ((this.m_tmpTruthTableData.Data[i] == 0) ? 15 : 0);
				}
				this.m_lineCheckboxes[i].IsChecked = (this.m_tmpTruthTableData.Data[i] > 0);
			}
			if (this.m_linearPanel.IsVisible)
			{
				this.m_switchViewButton.Text = "Table";
				if (this.m_switchViewButton.IsClicked)
				{
					this.m_linearPanel.IsVisible = false;
					this.m_gridPanel.IsVisible = true;
				}
			}
			else
			{
				this.m_switchViewButton.Text = "Linear";
				if (this.m_switchViewButton.IsClicked)
				{
					this.m_linearPanel.IsVisible = true;
					this.m_gridPanel.IsVisible = false;
				}
			}
			if (this.m_okButton.IsClicked)
			{
				this.m_truthTableData.Data = this.m_tmpTruthTableData.Data;
				this.Dismiss(true);
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(false);
			}
		}

		// Token: 0x0600186C RID: 6252 RVA: 0x000E4CD8 File Offset: 0x000E2ED8
		public void Dismiss(bool result)
		{
			DialogsManager.HideDialog(this);
			Action<bool> handler = this.m_handler;
			if (handler == null)
			{
				return;
			}
			handler(result);
		}

		// Token: 0x04001075 RID: 4213
		public Action<bool> m_handler;

		// Token: 0x04001076 RID: 4214
		public Widget m_linearPanel;

		// Token: 0x04001077 RID: 4215
		public Widget m_gridPanel;

		// Token: 0x04001078 RID: 4216
		public ButtonWidget m_okButton;

		// Token: 0x04001079 RID: 4217
		public ButtonWidget m_cancelButton;

		// Token: 0x0400107A RID: 4218
		public ButtonWidget m_switchViewButton;

		// Token: 0x0400107B RID: 4219
		public CheckboxWidget[] m_lineCheckboxes = new CheckboxWidget[16];

		// Token: 0x0400107C RID: 4220
		public TextBoxWidget m_linearTextBox;

		// Token: 0x0400107D RID: 4221
		public TruthTableData m_truthTableData;

		// Token: 0x0400107E RID: 4222
		public TruthTableData m_tmpTruthTableData;

		// Token: 0x0400107F RID: 4223
		public bool m_ignoreTextChanges;
	}
}
