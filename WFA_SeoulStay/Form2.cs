using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFA_SeoulStay.Properties;

namespace WFA_SeoulStay
{
    public partial class Form2 : Form
    {
        SessionEntities db = new SessionEntities();
        List<ItemModel> itens = new List<ItemModel>();
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            itens.Clear();
            this.BackColor = Colors.cinzaEsc;
            btnExit.BackColor = Colors.vermelho;
            dtg.GridColor = Colors.cinzaCla;
            btnAdd.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            Settings.Default.Token = "";
            Settings.Default.IsLogged = false;
            Settings.Default.Save();
            UserCon.Id = 0;

            new Form1().Show();
            this.Hide();
        }

        private void btnTrav_Click(object sender, EventArgs e)
        {
            dtg.ReadOnly = true;
            txtPesq.Show();
            btnAdd.Hide();
            CarregarTrav();
        }

        private void CarregarTrav()
        {
            dtg.Columns.Clear();

            dtg.Columns.Add("title", "Title");
            dtg.Columns.Add("cap", "Capacity");
            dtg.Columns.Add("area", "Area");
            dtg.Columns.Add("type", "Type");

            var b = db.Items.Select(i => new { Title = i.Title, Cap = i.Capacity, Area = i.Area.ID, Tipo = i.ItemType.ID }).ToList();

            foreach (var j in b)
            {
                var a = db.Areas.Where(i => i.ID == j.Area).FirstOrDefault();
                var c = db.ItemTypes.Where(i => i.ID == j.Tipo).FirstOrDefault();

                dtg.Rows.Add(j.Title, j.Cap, a.Name, c.Name);
            }

            lblItems.Text = $"Itens encontrados: {dtg.Rows.Count}";
        }

        private void txtPesq_TextChanged(object sender, EventArgs e)
        {
            if (!txtPesq.Text.Equals(""))
            {
                dtg.Columns.Clear();

                dtg.Columns.Add("title", "Title");
                dtg.Columns.Add("cap", "Capacity");
                dtg.Columns.Add("area", "Area");
                dtg.Columns.Add("type", "Type");

                var b = db.Items.Where(i => i.Title.StartsWith(txtPesq.Text)).Select(i => new { Title = i.Title, Cap = i.Capacity, Area = i.Area.ID, Tipo = i.ItemType.ID }).ToList();

                foreach (var j in b)
                {
                    var a = db.Areas.Where(i => i.ID == j.Area).FirstOrDefault();
                    var c = db.ItemTypes.Where(i => i.ID == j.Tipo).FirstOrDefault();

                    dtg.Rows.Add(j.Title, j.Cap, a.Name, c.Name);
                }

                lblItems.Text = $"Itens encontrados: {dtg.Rows.Count}";
            } else
            {
                CarregarTrav();
            }
        }

        private void btnOw_Click(object sender, EventArgs e)
        {
            txtPesq.Hide();
            btnAdd.Show();
            CarregarOw();
        }

        private void CarregarOw()
        {
            dtg.Columns.Clear();

            dtg.Columns.Add("title", "Title");
            dtg.Columns.Add("cap", "Capacity");
            dtg.Columns.Add("area", "Area");
            dtg.Columns.Add("type", "Type");

            DataGridViewLinkColumn link = new DataGridViewLinkColumn()
            {
                Text = "Edit Details",
                Name = "edit"
            };
            dtg.Columns.Add(link);

            var b = db.Items.Where(i => i.User.ID == UserCon.Id).Select(i => new { Title = i.Title, Cap = i.Capacity, Area = i.Area.ID, Tipo = i.ItemType.ID }).ToList();

            foreach (var j in b)
            {
                var a = db.Areas.Where(i => i.ID == j.Area).FirstOrDefault();
                var c = db.ItemTypes.Where(i => i.ID == j.Tipo).FirstOrDefault();

                dtg.Rows.Add(j.Title, j.Cap, a.Name, c.Name, "Edit Details");
            }

            lblItems.Text = $"Itens encontrados: {dtg.Rows.Count}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            new Form4().Show();
            this.Hide();
        }

        private void dtg_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtg.Columns[e.ColumnIndex].Name == "edit")
            {
                dtg.ReadOnly = false;
            }
        }

        private void dtg_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}