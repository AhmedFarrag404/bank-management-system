using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BankSystemWinForms.Core;

namespace BankSystemWinForms.UI.Panels
{
    public class pnlLoginRegister : Panel
    {
        private DataGridView _grid;
        private Label _lblCount;

        public pnlLoginRegister()
        {
            BuildUi();
            LoadData();
        }

        private void BuildUi()
        {
            BackColor = Theme.Background;

            var header = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 70, FlowDirection = FlowDirection.LeftToRight };
            var title = UiFactory.MakeTitle("Login Register");
            title.Margin = new Padding(0, 0, 24, 0);

            var btnRefresh = UiFactory.GhostButton("Refresh", 100);
            btnRefresh.Margin = new Padding(0, 4, 0, 0);
            btnRefresh.Click += (s, e) => LoadData();

            header.Controls.Add(title);
            header.Controls.Add(btnRefresh);

            _lblCount = UiFactory.MakeSubTitle("");
            _lblCount.Dock = DockStyle.Top;
            _lblCount.Padding = new Padding(0, 0, 0, 8);

            var card = UiFactory.MakeCard();
            card.Dock = DockStyle.Fill;
            _grid = UiFactory.MakeGrid();
            card.Controls.Add(_grid);

            Controls.Add(card);
            Controls.Add(_lblCount);
            Controls.Add(header);
        }

        private void LoadData()
        {
            var rows = clsUser.GetLoginRegisterList()
                .Select(r => new { r.DateTime, r.UserName, Permissions = r.Permissions == -1 ? "Full Access" : r.Permissions.ToString() })
                .Reverse()
                .ToList();

            _grid.DataSource = rows;
            _lblCount.Text = $"{rows.Count} login record(s)";
        }
    }
}
