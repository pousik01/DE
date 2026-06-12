namespace EfSolar
{
    partial class tovars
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
            pictureBox1 = new PictureBox();
            Category = new Label();
            label2 = new Label();
            Naming = new Label();
            Description = new Label();
            Creator = new Label();
            Postavshik = new Label();
            Price = new Label();
            Unit = new Label();
            Quantity = new Label();
            Skidka = new Label();
            Update = new Button();
            Delete = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(27, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(306, 282);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Category
            // 
            Category.AutoSize = true;
            Category.Location = new Point(379, 22);
            Category.Name = "Category";
            Category.Size = new Size(50, 20);
            Category.TabIndex = 1;
            Category.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(500, 22);
            label2.Name = "label2";
            label2.Size = new Size(13, 20);
            label2.TabIndex = 2;
            label2.Text = "|";
            // 
            // Naming
            // 
            Naming.AutoSize = true;
            Naming.Location = new Point(576, 22);
            Naming.Name = "Naming";
            Naming.Size = new Size(50, 20);
            Naming.TabIndex = 3;
            Naming.Text = "label1";
            // 
            // Description
            // 
            Description.AutoSize = true;
            Description.Location = new Point(379, 74);
            Description.Name = "Description";
            Description.Size = new Size(138, 20);
            Description.TabIndex = 4;
            Description.Text = "Описание товара: ";
            // 
            // Creator
            // 
            Creator.AutoSize = true;
            Creator.Location = new Point(379, 117);
            Creator.Name = "Creator";
            Creator.Size = new Size(125, 20);
            Creator.TabIndex = 5;
            Creator.Text = "Производитель: ";
            // 
            // Postavshik
            // 
            Postavshik.AutoSize = true;
            Postavshik.Location = new Point(379, 152);
            Postavshik.Name = "Postavshik";
            Postavshik.Size = new Size(93, 20);
            Postavshik.TabIndex = 6;
            Postavshik.Text = "Поставщик: ";
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Location = new Point(379, 194);
            Price.Name = "Price";
            Price.Size = new Size(52, 20);
            Price.TabIndex = 7;
            Price.Text = "Цена: ";
            // 
            // Unit
            // 
            Unit.AutoSize = true;
            Unit.Location = new Point(381, 237);
            Unit.Name = "Unit";
            Unit.Size = new Size(158, 20);
            Unit.TabIndex = 8;
            Unit.Text = "Единица измерения: ";
            // 
            // Quantity
            // 
            Quantity.AutoSize = true;
            Quantity.Location = new Point(381, 277);
            Quantity.Name = "Quantity";
            Quantity.Size = new Size(168, 20);
            Quantity.TabIndex = 9;
            Quantity.Text = "Количество на складе: ";
            // 
            // Skidka
            // 
            Skidka.AutoSize = true;
            Skidka.Font = new Font("Segoe UI", 30F);
            Skidka.ForeColor = Color.IndianRed;
            Skidka.Location = new Point(1016, 117);
            Skidka.Name = "Skidka";
            Skidka.Size = new Size(70, 67);
            Skidka.TabIndex = 10;
            Skidka.Text = "%";
            Skidka.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Update
            // 
            Update.BackColor = Color.SpringGreen;
            Update.Location = new Point(687, 261);
            Update.Name = "Update";
            Update.Size = new Size(116, 43);
            Update.TabIndex = 11;
            Update.Text = "Изменить";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.BackColor = Color.IndianRed;
            Delete.Location = new Point(828, 261);
            Delete.Name = "Delete";
            Delete.Size = new Size(118, 43);
            Delete.TabIndex = 12;
            Delete.Text = "Удалить";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // tovars
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Skidka);
            Controls.Add(Quantity);
            Controls.Add(Unit);
            Controls.Add(Price);
            Controls.Add(Postavshik);
            Controls.Add(Creator);
            Controls.Add(Description);
            Controls.Add(Naming);
            Controls.Add(label2);
            Controls.Add(Category);
            Controls.Add(pictureBox1);
            Name = "tovars";
            Size = new Size(1208, 325);
            Load += order_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label Category;
        private Label label2;
        private Label Naming;
        private Label Description;
        private Label Creator;
        private Label Postavshik;
        private Label Price;
        private Label Unit;
        private Label Quantity;
        private Label Skidka;
        private Button Update;
        private Button Delete;
    }
}
