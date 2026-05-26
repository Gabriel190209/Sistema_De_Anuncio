using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_SeoulStay
{
    public partial class Form4 : Form
    {
        SessionEntities db = new SessionEntities();
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.BackColor = Colors.cinzaEsc;
            btnAdd.BackColor = Colors.marrom;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Deseja mesmo adicionar item?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                if (!txtTitle.Text.Equals("") && !txtArea.Text.Equals("") && !txtType.Text.Equals(""))
                {

                    try
                    {
                        var b = db.Users.First(i => i.ID == UserCon.Id);
                        var c = db.ItemTypes.First(i => i.Name == txtType.Text);
                        var d = db.Areas.First(i => i.Name == txtArea.Text);

                        Item item = new Item()
                        {
                            User = b,
                            ItemType = c,
                            Area = d,
                            Title = txtTitle.Text,
                            Capacity = (int)numCap.Value,
                            NumberOfBeds = 5,
                            NumberOfBedrooms = 3,
                            NumberOfBathrooms = 2,
                            ExactAddress = "Alvares Machado",
                            ApproximateAddress = "Prudente",
                            Description = "Muito legal",
                            HostRules = "Not run",
                            MinimumNights = 1,
                            MaximumNights = 10000
                        };

                        db.AddToItems(item);
                        db.SaveChanges();

                        new Form2().Show();
                        this.Hide();

                    }
                    catch (Exception ex)
                    {
                        $"Tipo ou Area inválido".Alert();
                    }

                } else
                {
                    "Não podem haver campos vazios".Alert();
                }
            } else
            {
                return;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            new Form2().Show();
            this.Hide();
        }
    }
}
