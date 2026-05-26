using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WFA_SeoulStay.Properties;

namespace WFA_SeoulStay
{
    public partial class Form1 : Form
    {
        SessionEntities db = new SessionEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.BackColor = Colors.cinzaEsc;
            btnExit.BackColor = Colors.vermelho;
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShow.Checked)
            {
                txtPass.UseSystemPasswordChar = false;
            } else
            {
                txtPass.UseSystemPasswordChar = true;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!txtEmploy.Text.Equals("") && !txtUser.Text.Equals("") && !txtPass.Text.Equals(""))
            {
                try
                {
                    int id = Convert.ToInt32(txtEmploy.Text);

                    var b = db.Users.Where(i => i.UserType.ID == id && i.Username == txtUser.Text && i.Password == txtPass.Text).FirstOrDefault();

                    if (b == null)
                    {
                        "Usuario não encontrado".Alert();
                        return;
                    }

                    if (chkKeep.Checked)
                    {
                        Settings.Default.Token = "user";
                        Settings.Default.IsLogged = true;
                        Settings.Default.Save();
                    }
                    else
                    {
                        Settings.Default.Token = "";
                        Settings.Default.IsLogged = false;
                        Settings.Default.Save();
                    }

                    UserCon.Id = (int)b.ID;
                    new Form2().Show();
                    this.Hide();

                } catch (Exception ex)
                {
                    $"{ex.Message} (Employee)".Alert();
                }

            } else
            {
                "Nao podem haver campos vazios".Alert();
            }
        }

        private void linkCreate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Form3().Show();
            this.Hide();
        }
    }
}
