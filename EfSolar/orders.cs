using EfSolar.Models;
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
    public partial class orders : UserControl
    {
        private Order order;
        public orders(string role, Order? order = null)
        {
            InitializeComponent();
            this.order = order;
            Order1 orderData;
            PostPoint post;
            using (var DbContext = new InvalidRealeaseContext())
            {
                orderData = DbContext.Orders1.FirstOrDefault(u => u.Id == order.IdOrder);
                post = DbContext.PostPoints.FirstOrDefault(u => u.Id == order.PostPoint);
            }
            article.Text += orderData.Article;
            status.Text += order.Status;
            PostPoint.Text += post.City + ", " + post.Street + ", " + post.Home + ", " + post.Index;
            OrderDate.Text += order.DateOrder;
            DeliveryDate.Text = order.DateDestination.ToString();
            if(role != "администратор")
            {
                button1.Visible = false;
                button2.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new orderCU(true, order);
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using(var DbContext = new InvalidRealeaseContext())
            {
                var result = MessageBox.Show("Вы уверены?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DbContext.Orders.Remove(order);
                        DbContext.Orders1.Remove(DbContext.Orders1.FirstOrDefault(u => u.Id == order.IdOrder));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Не удалось удалить объект");
                        return;
                    }
                    DbContext.SaveChanges();
                    main.Instance.fillData();
                }
                else
                {
                    return;
                }
            }
        }

        private void orders_Load(object sender, EventArgs e)
        {

        }
    }
}
