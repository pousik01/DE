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
using System.Xml.Schema;

namespace EfSolar
{
    public partial class orderCU : Form
    {
        private Order? order;
        private bool isEdit;
        public orderCU(bool isEdit = false, Order? order = null)
        {
            InitializeComponent();
            using (var DbContext = new InvalidRealeaseContext())
            {
                var tovars = DbContext.Tovars.ToList();
                article.DataSource = tovars;
                article.DisplayMember = "Артикул";
            }
            if (order != null)
            {
                this.isEdit = isEdit;
                this.order = order;
                Order1 orderData;
                PostPoint post;
                using (var DbContext = new InvalidRealeaseContext())
                {
                    orderData = DbContext.Orders1.FirstOrDefault(u => u.Id == order.IdOrder);
                    post = DbContext.PostPoints.FirstOrDefault(u => u.Id == order.PostPoint);
                }
                status.Text = order.Status;
                article.Text = orderData.Article;
                quantity.Text = orderData.Quantity.ToString();
                OrderDate.Value = (DateTime?)order.DateOrder ?? DateTime.Now;
                OrderDestination.Value = (DateTime?)order.DateDestination ?? DateTime.Now;
                Surname.Text = order.Surname;
                Naming.Text = order.Name;
                Patronymic.Text = order.Patronomyc;
                Index.Text = post.Index.ToString();
                City.Text = post.City;
                Street.Text = post.Street;
                House.Text = post.Home.ToString();
                Code.Text = order.Code.ToString();
                status.Text = order.Status;
            }
        }

        private void orderCU_Load(object sender, EventArgs e)
        {

        }

        private void updateCreate()
        {
            using (var DbContext = new InvalidRealeaseContext())
            {
                Order order;
                Order1 orderData;
                PostPoint post;
                if (isEdit)
                {
                    order = DbContext.Orders.FirstOrDefault(u => u.Id == this.order.Id);
                    orderData = DbContext.Orders1.FirstOrDefault(u => u.Id == this.order.IdOrder);
                    post = DbContext.PostPoints.FirstOrDefault(u => u.Id == this.order.PostPoint);
                }
                else
                {
                    order = new Order();
                    orderData = new Order1();
                    post = new PostPoint();
                }
                order.Surname = Surname.Text;
                order.Name = Naming.Text;
                order.Patronomyc = Patronymic.Text;
                order.DateOrder = OrderDate.Value;
                order.DateDestination = OrderDestination.Value;
                try
                {
                    post.Index = Convert.ToDouble(Index.Text);
                    post.Home = Convert.ToDouble(House.Text);
                    order.Code = Convert.ToDouble(Code.Text);
                    orderData.Quantity = Convert.ToDouble(quantity.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Некорректные данные");
                    return;
                }
                post.City = City.Text;
                post.Street = Street.Text;
                orderData.Article = article.Text;
                order.Status = status.Text;
                if (!isEdit)
                {
                    var temp = DbContext.Orders1.Add(orderData);
                    DbContext.SaveChanges();
                    order.IdOrder = temp.Entity.Id;
                    var temp2 = DbContext.PostPoints.Add(post);
                    DbContext.SaveChanges();
                    order.PostPoint = temp2.Entity.Id;
                    DbContext.Orders.Add(order);
                }
                DbContext.SaveChanges();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            updateCreate();
            MessageBox.Show("Успешно");
            main.Instance.fillData();
            this.Close();
        }
    }
}
