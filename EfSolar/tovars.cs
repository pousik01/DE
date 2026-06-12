using EfSolar.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EfSolar
{
    public partial class tovars : UserControl
    {
        private string article;
        private Tovar tovar;
        public tovars(string role, string category, string naming, string description, string creator, string postavshik, double? price, string unit, double? quantity, double? skidka, string? image, string article)
        {
            InitializeComponent();
            this.article = article;
            Category.Text = category;
            Naming.Text = naming;
            Description.Text += description;
            Creator.Text += creator;
            Postavshik.Text += postavshik;
            Price.Text += price.ToString();
            Unit.Text += unit;
            Quantity.Text += quantity.ToString();
            Skidka.Text = skidka.ToString();
            if (image != null)
            {
                try
                {
                    var arr = image.Split(".");
                    pictureBox1.Image = (Image)Properties.Resources.ResourceManager.GetObject(arr[0]);
                }
                catch (Exception ex)
                {
                    pictureBox1.Image = (Image)Properties.Resources.ResourceManager.GetObject("picture");
                }
            }
            else
            {
                pictureBox1.Image = (Image)Properties.Resources.ResourceManager.GetObject("picture");
            }
            using (var DbContext = new InvalidRealeaseContext())
            {
                Tovar tovar = DbContext.Tovars.FirstOrDefault(u => u.Артикул == article);
                this.tovar = tovar;
            }
            if (role != "администратор" && role != "менеджер")
            {
                Delete.Visible = false;
                Update.Visible = false;
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            using(var DbContext = new InvalidRealeaseContext())
            {
                DbContext.Tovars.Remove(tovar);
                var result = MessageBox.Show("Вы уверены?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    DbContext.SaveChanges();
                    main.Instance.fillData();
                }
                else
                {
                    return;
                }
                
            }
        }

        private void order_Load(object sender, EventArgs e)
        {

        }

        private void Update_Click(object sender, EventArgs e)
        {
            var form = new tovarCU(true, tovar);
            form.ShowDialog();
        }
    }
}
