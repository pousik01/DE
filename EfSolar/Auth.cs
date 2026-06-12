using EfSolar.Models;

namespace EfSolar
{
    public partial class Auth : Form
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = loginText.Text;
            string pwd = pwdText.Text;
            using (var DbContext = new InvalidRealeaseContext())
            {
                var user = DbContext.UserData.FirstOrDefault(u => u.Логин == login && u.Пароль == pwd);
                if (user != null)
                {
                    next_form(user.РольСотрудника, user);
                }
                else
                {
                    MessageBox.Show("Пользователь не найден");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вы вошли в роли гостя");
            next_form("Гость");
        }

        private void next_form(string role, UserDatum? user = null)
        {
            var form = new main(role, user);
            form.ShowDialog();
        }

        private void Auth_Load(object sender, EventArgs e)
        {

        }
    }
}
