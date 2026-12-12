using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankSystemWinForms.UI
{
    /// <summary>
    /// Factory helpers for building consistently-styled controls (named UiFactory to avoid clashing with Control.Controls) without a visual designer.
    /// </summary>
    public static class UiFactory
    {
        public static Button MakeButton(string text, Color backColor, Color foreColor, int width = 140, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = height,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.FontBold,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.08f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.16f);
            return btn;
        }

        public static Button PrimaryButton(string text, int width = 140, int height = 36) =>
            MakeButton(text, Theme.Primary, Theme.White, width, height);

        public static Button SuccessButton(string text, int width = 140, int height = 36) =>
            MakeButton(text, Theme.Success, Theme.White, width, height);

        public static Button DangerButton(string text, int width = 140, int height = 36) =>
            MakeButton(text, Theme.Danger, Theme.White, width, height);

        public static Button GhostButton(string text, int width = 140, int height = 36)
        {
            var btn = MakeButton(text, Theme.White, Theme.TextDark, width, height);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Theme.Border;
            return btn;
        }

        public static TextBox MakeTextBox(int width = 240)
        {
            return new TextBox
            {
                Width = width,
                Font = Theme.FontRegular,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static Label MakeLabel(string text, bool bold = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = bold ? Theme.FontBold : Theme.FontRegular,
                ForeColor = Theme.TextDark
            };
        }

        public static Label MakeTitle(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = Theme.FontTitle,
                ForeColor = Theme.TextDark
            };
        }

        public static Label MakeSubTitle(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = Theme.FontSubTitle,
                ForeColor = Theme.TextMuted
            };
        }

        public static Panel MakeCard()
        {
            var p = new Panel
            {
                BackColor = Theme.CardBackground,
                Padding = new Padding(20),
                BorderStyle = BorderStyle.None
            };
            p.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            return p;
        }

        public static DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Theme.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                Font = Theme.FontGrid,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Theme.Border
            };
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Theme.Sidebar;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.White;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.FontGridHeader;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.Padding = new Padding(4, 4, 4, 4);
            grid.DefaultCellStyle.SelectionBackColor = Theme.PrimaryDark;
            grid.DefaultCellStyle.SelectionForeColor = Theme.White;
            grid.RowTemplate.Height = 30;
            grid.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F9FAFB");
            return grid;
        }

        /// <summary>Adds a labeled TextBox row inside a TableLayoutPanel-style form and returns the TextBox.</summary>
        public static TextBox AddFormRow(FlowLayoutPanel container, string labelText, int labelWidth = 140, int boxWidth = 260)
        {
            var row = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, Margin = new Padding(0, 6, 0, 6) };
            var lbl = MakeLabel(labelText);
            lbl.Width = labelWidth;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            var box = MakeTextBox(boxWidth);
            row.Controls.Add(lbl);
            row.Controls.Add(box);
            container.Controls.Add(row);
            return box;
        }
    }
}
