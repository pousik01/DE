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
    public partial class tovarCU : Form
    {
        private bool isEdit;
        private Tovar tovar;

        public tovarCU(bool isEdit = false, Tovar? tovar = null)
        {
            InitializeComponent();
            this.isEdit = isEdit;
            if (isEdit)
            {
                this.tovar = tovar;
                Article.Text = tovar.Артикул;
                Skidka.Text = tovar.ДействующаяСкидка.ToString();
                Quantity.Text = tovar.КолВоНаСкладе.ToString();
                Price.Text = tovar.Цена.ToString();
                Category.Text = tovar.КатегорияТовара;
                Naming.Text = tovar.НаименованиеТовара;
                Description.Text = tovar.ОписаниеТовара;
                Unit.Text = tovar.ЕдиницаИзмерения;
                Postavshik.Text = tovar.Поставщик;
                Creator.Text = tovar.Производитель;
                Picture.Text = tovar.Фото;
            }
        }

        private void createTovar()
        {
            using (var DbContext = new InvalidRealeaseContext())
            {
                var tovar = new Tovar();
                tovar.Артикул = Article.Text;
                try
                {
                    tovar.ДействующаяСкидка = Convert.ToDouble(Skidka.Text);
                    tovar.КолВоНаСкладе = Convert.ToDouble(Quantity.Text);
                    tovar.Цена = Convert.ToDouble(Price.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Указаны неверно данные в полях: ДействующаяСкидка, КолВоНаСкладе, Цена");
                    return;
                }
                tovar.КатегорияТовара = Category.Text;
                tovar.ЕдиницаИзмерения = Unit.Text;
                tovar.НаименованиеТовара = Naming.Text;
                tovar.ОписаниеТовара = Description.Text;
                tovar.Поставщик = Postavshik.Text;
                tovar.Производитель = Creator.Text;
                tovar.Фото = Picture.Text;
                DbContext.Tovars.Add(tovar);
                DbContext.SaveChanges();
            }
        }

        private void updateTovar()
        {
            using (var DbContext = new InvalidRealeaseContext())
            {
                var tovar = DbContext.Tovars.FirstOrDefault(u => u.Артикул == this.tovar.Артикул);
                tovar.Артикул = Article.Text;
                try
                {
                    tovar.ДействующаяСкидка = Convert.ToDouble(Skidka.Text);
                    tovar.КолВоНаСкладе = Convert.ToDouble(Quantity.Text);
                    tovar.Цена = Convert.ToDouble(Price.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Указаны неверно данные в полях: ДействующаяСкидка, КолВоНаСкладе, Цена");
                    return;
                }
                tovar.КатегорияТовара = Category.Text;
                tovar.ЕдиницаИзмерения = Unit.Text;
                tovar.НаименованиеТовара = Naming.Text;
                tovar.ОписаниеТовара = Description.Text;
                tovar.Поставщик = Postavshik.Text;
                tovar.Производитель = Creator.Text;
                tovar.Фото = Picture.Text;
                DbContext.SaveChanges();
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (isEdit)
            {
                updateTovar();
                main.Instance.fillData();
                this.Close();
            }
            else
            {
                createTovar();
                main.Instance.fillData();
                this.Close();
            }
        }

        private void tovarCU_Load(object sender, EventArgs e)
        {

        }
    }
}
