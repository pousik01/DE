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
    public partial class main : Form
    {
        public static main Instance { get; private set; }
        private string role;
        private bool isOrders = false;
        private bool desc = false;
        public main(string role, UserDatum? user = null)
        {
            InitializeComponent();
            Instance = this;
            label1.Text += role;
            role = role.Trim().ToLower();
            this.role = role;
            if (user != null)
            {
                label2.Text = user.Фио;
            }
            fillData();
            if (role != "администратор" && role != "менеджер")
            {
                button1.Visible = false;
                button2.Visible = false;
            }
        }

        public void fillData(bool sort = false)
        {
            flowLayoutPanel1.Controls.Clear();
            using (var DbContext = new InvalidRealeaseContext())
            {
                if (isOrders)
                {
                    IQueryable<Order> order = DbContext.Orders;
                    if (sort)
                    {
                        if (!desc)
                        {
                            order = order.OrderBy(x => x.Name);
                        }
                        else
                        {
                            order = order.OrderByDescending(x => x.Name);
                        }
                    }
                    foreach (var item in order)
                    {
                        var panel = new orders(role, item);
                        flowLayoutPanel1.Controls.Add(panel);
                    }
                }
                else
                {
                    IQueryable<Tovar> tovars = DbContext.Tovars;
                    if (sort)
                    {
                        if (!desc)
                        {
                            tovars = tovars.OrderBy(o => o.Цена);
                        }
                        else
                        {
                            tovars = tovars.OrderByDescending(o => o.Цена);
                        }

                    }
                    foreach (var item in tovars)
                    {
                        var panel = new tovars(role, item.КатегорияТовара, item.НаименованиеТовара, item.ОписаниеТовара, item.Производитель, item.Поставщик, item.Цена, item.ЕдиницаИзмерения, item.КолВоНаСкладе, item.ДействующаяСкидка, item.Фото, item.Артикул);
                        flowLayoutPanel1.Controls.Add(panel);
                    }
                }
            }
        }


        private void main_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (isOrders)
            {
                var form = new orderCU();
                form.ShowDialog();
            }
            else
            {
                var form = new tovarCU();
                form.ShowDialog();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            isOrders = !isOrders;
            if (isOrders)
            {
                button2.Text = "Товары";
                this.Text = "Заказы";
                fillData();
            }
            else
            {
                fillData();
                this.Text = "Товары";
                button2.Text = "Заказы";
            }
        }

        //Поиск по полю textBox1
        private void search()
        {
            flowLayoutPanel1.Controls.Clear();
            var searchData = textBox1.Text.Trim().ToLower();
            if (searchData == "")
            {
                fillData();
                return;
            }
            if (isOrders)
            {
                using (var DbContext = new InvalidRealeaseContext())
                {
                    var orders = DbContext.Orders;
                    var filtered = orders.Where(o =>
                        (o.Id.ToString().Trim().ToLower() == searchData) ||
                        (o.Name.ToString().Trim().ToLower() == searchData) ||
                        (o.Surname.ToString().Trim().ToLower() == searchData) ||
                        (o.Patronomyc.ToString().Trim().ToLower() == searchData) ||
                        (o.Status.ToString().Trim().ToLower() == searchData) ||
                        (o.Code.ToString().Trim().ToLower() == searchData)
                     ).ToList();
                    foreach (var order in filtered)
                    {
                        var panel = new orders(role, order);
                        flowLayoutPanel1.Controls.Add(panel);
                    }
                }
            }
            else
            {
                using (var DbContext = new InvalidRealeaseContext())
                {
                    var tovars = DbContext.Tovars;
                    var filtered = tovars.Where(o =>
                        (o.Артикул.Trim().ToLower() == searchData) ||
                        (o.ДействующаяСкидка.ToString().Trim().ToLower() == searchData) ||
                        (o.ЕдиницаИзмерения.ToString().Trim().ToLower() == searchData) ||
                        (o.КатегорияТовара.ToString().Trim().ToLower() == searchData) ||
                        (o.КолВоНаСкладе.ToString().Trim().ToLower() == searchData) ||
                        (o.НаименованиеТовара.ToString().Trim().ToLower() == searchData) ||
                        (o.ОписаниеТовара.ToString().Trim().ToLower() == searchData) ||
                        (o.Поставщик.ToString().Trim().ToLower() == searchData) ||
                        (o.Производитель.ToString().Trim().ToLower() == searchData) ||
                        (o.Цена.ToString().Trim().ToLower() == searchData)
                     ).ToList();
                    foreach (var tovar in filtered)
                    {
                        var panel = new tovars(role, tovar.КатегорияТовара, tovar.НаименованиеТовара, tovar.ОписаниеТовара, tovar.Производитель, tovar.Поставщик, tovar.Цена, tovar.ЕдиницаИзмерения, tovar.КолВоНаСкладе, tovar.ДействующаяСкидка, tovar.Фото, tovar.Артикул);
                        flowLayoutPanel1.Controls.Add(panel);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            search();
        }

        //Сортировка
        private void button4_Click(object sender, EventArgs e)
        {
            fillData(true);
            if (!desc)
            {
                button4.Text = "По убыванию";
                desc = !desc;
            }
            else
            {
                button4.Text = "По возрастанию";
                desc = !desc;
            }
        }
    }
}
