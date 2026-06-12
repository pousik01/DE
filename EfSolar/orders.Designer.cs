namespace EfSolar
{
    partial class orders
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            DeliveryDate = new Label();
            article = new Label();
            status = new Label();
            PostPoint = new Label();
            OrderDate = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Chartreuse;
            button1.Location = new Point(808, 157);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Изменить";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.IndianRed;
            button2.Location = new Point(929, 157);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 1;
            button2.Text = "Удалить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // DeliveryDate
            // 
            DeliveryDate.AutoSize = true;
            DeliveryDate.Font = new Font("Segoe UI", 20F);
            DeliveryDate.Location = new Point(808, 53);
            DeliveryDate.Name = "DeliveryDate";
            DeliveryDate.Size = new Size(242, 46);
            DeliveryDate.TabIndex = 2;
            DeliveryDate.Text = "Дата доставки";
            // 
            // article
            // 
            article.AutoSize = true;
            article.Location = new Point(27, 19);
            article.Name = "article";
            article.Size = new Size(121, 20);
            article.TabIndex = 3;
            article.Text = "Артикул заказа: ";
            // 
            // status
            // 
            status.AutoSize = true;
            status.Location = new Point(27, 53);
            status.Name = "status";
            status.Size = new Size(108, 20);
            status.TabIndex = 4;
            status.Text = "Статус заказа: ";
            // 
            // PostPoint
            // 
            PostPoint.AutoSize = true;
            PostPoint.Location = new Point(27, 88);
            PostPoint.Name = "PostPoint";
            PostPoint.Size = new Size(164, 20);
            PostPoint.TabIndex = 5;
            PostPoint.Text = "Адрес пункта выдачи: ";
            // 
            // OrderDate
            // 
            OrderDate.AutoSize = true;
            OrderDate.Location = new Point(27, 127);
            OrderDate.Name = "OrderDate";
            OrderDate.Size = new Size(97, 20);
            OrderDate.TabIndex = 6;
            OrderDate.Text = "Дата заказа: ";
            // 
            // orders
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(OrderDate);
            Controls.Add(PostPoint);
            Controls.Add(status);
            Controls.Add(article);
            Controls.Add(DeliveryDate);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "orders";
            Size = new Size(1105, 207);
            Load += orders_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label DeliveryDate;
        private Label article;
        private Label status;
        private Label PostPoint;
        private Label OrderDate;
    }
}
