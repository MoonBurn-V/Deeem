namespace FitAIS
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label названиеLabel;
            System.Windows.Forms.Label описаниеLabel;
            System.Windows.Forms.Label цена_в_суткиLabel;
            System.Windows.Forms.Label статусLabel;
            System.Windows.Forms.Label количество_на_складеLabel;
            System.Windows.Forms.Label фотоLabel;
            System.Windows.Forms.Label название_категорииLabel;
            System.Windows.Forms.Label описание_категорииLabel;
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.categoriesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sportInvDataSet = new FitAIS.SportInvDataSet();
            this.inventoryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.inventoryTableAdapter = new FitAIS.SportInvDataSetTableAdapters.InventoryTableAdapter();
            this.tableAdapterManager = new FitAIS.SportInvDataSetTableAdapters.TableAdapterManager();
            this.categoriesTableAdapter = new FitAIS.SportInvDataSetTableAdapters.CategoriesTableAdapter();
            this.invCategBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.invCategTableAdapter = new FitAIS.SportInvDataSetTableAdapters.InvCategTableAdapter();
            this.названиеTextBox = new System.Windows.Forms.TextBox();
            this.описаниеTextBox = new System.Windows.Forms.TextBox();
            this.цена_в_суткиTextBox = new System.Windows.Forms.TextBox();
            this.статусTextBox = new System.Windows.Forms.TextBox();
            this.количество_на_складеTextBox = new System.Windows.Forms.TextBox();
            this.фотоTextBox = new System.Windows.Forms.TextBox();
            this.название_категорииTextBox = new System.Windows.Forms.TextBox();
            this.описание_категорииTextBox = new System.Windows.Forms.TextBox();
            названиеLabel = new System.Windows.Forms.Label();
            описаниеLabel = new System.Windows.Forms.Label();
            цена_в_суткиLabel = new System.Windows.Forms.Label();
            статусLabel = new System.Windows.Forms.Label();
            количество_на_складеLabel = new System.Windows.Forms.Label();
            фотоLabel = new System.Windows.Forms.Label();
            название_категорииLabel = new System.Windows.Forms.Label();
            описание_категорииLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(312, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 37);
            this.label1.TabIndex = 9;
            this.label1.Text = "Инвентарь";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(704, 25);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 32);
            this.button1.TabIndex = 8;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // categoriesBindingSource
            // 
            this.categoriesBindingSource.DataMember = "Categories";
            this.categoriesBindingSource.DataSource = this.sportInvDataSet;
            // 
            // sportInvDataSet
            // 
            this.sportInvDataSet.DataSetName = "SportInvDataSet";
            this.sportInvDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // inventoryBindingSource
            // 
            this.inventoryBindingSource.DataMember = "Inventory";
            this.inventoryBindingSource.DataSource = this.sportInvDataSet;
            // 
            // inventoryTableAdapter
            // 
            this.inventoryTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = this.categoriesTableAdapter;
            this.tableAdapterManager.InventoryTableAdapter = this.inventoryTableAdapter;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = FitAIS.SportInvDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsersTableAdapter = null;
            // 
            // categoriesTableAdapter
            // 
            this.categoriesTableAdapter.ClearBeforeFill = true;
            // 
            // invCategBindingSource
            // 
            this.invCategBindingSource.DataMember = "InvCateg";
            this.invCategBindingSource.DataSource = this.sportInvDataSet;
            // 
            // invCategTableAdapter
            // 
            this.invCategTableAdapter.ClearBeforeFill = true;
            // 
            // названиеLabel
            // 
            названиеLabel.AutoSize = true;
            названиеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            названиеLabel.Location = new System.Drawing.Point(12, 100);
            названиеLabel.Name = "названиеLabel";
            названиеLabel.Size = new System.Drawing.Size(102, 24);
            названиеLabel.TabIndex = 10;
            названиеLabel.Text = "Название:";
            // 
            // названиеTextBox
            // 
            this.названиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Название", true));
            this.названиеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.названиеTextBox.Location = new System.Drawing.Point(157, 100);
            this.названиеTextBox.Name = "названиеTextBox";
            this.названиеTextBox.Size = new System.Drawing.Size(194, 29);
            this.названиеTextBox.TabIndex = 11;
            // 
            // описаниеLabel
            // 
            описаниеLabel.AutoSize = true;
            описаниеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            описаниеLabel.Location = new System.Drawing.Point(12, 143);
            описаниеLabel.Name = "описаниеLabel";
            описаниеLabel.Size = new System.Drawing.Size(105, 24);
            описаниеLabel.TabIndex = 11;
            описаниеLabel.Text = "Описание:";
            // 
            // описаниеTextBox
            // 
            this.описаниеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Описание", true));
            this.описаниеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.описаниеTextBox.Location = new System.Drawing.Point(157, 143);
            this.описаниеTextBox.Name = "описаниеTextBox";
            this.описаниеTextBox.Size = new System.Drawing.Size(194, 29);
            this.описаниеTextBox.TabIndex = 12;
            // 
            // цена_в_суткиLabel
            // 
            цена_в_суткиLabel.AutoSize = true;
            цена_в_суткиLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            цена_в_суткиLabel.Location = new System.Drawing.Point(12, 188);
            цена_в_суткиLabel.Name = "цена_в_суткиLabel";
            цена_в_суткиLabel.Size = new System.Drawing.Size(129, 24);
            цена_в_суткиLabel.TabIndex = 12;
            цена_в_суткиLabel.Text = "Цена в сутки:";
            // 
            // цена_в_суткиTextBox
            // 
            this.цена_в_суткиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Цена в сутки", true));
            this.цена_в_суткиTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.цена_в_суткиTextBox.Location = new System.Drawing.Point(157, 185);
            this.цена_в_суткиTextBox.Name = "цена_в_суткиTextBox";
            this.цена_в_суткиTextBox.Size = new System.Drawing.Size(194, 29);
            this.цена_в_суткиTextBox.TabIndex = 13;
            // 
            // статусLabel
            // 
            статусLabel.AutoSize = true;
            статусLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            статусLabel.Location = new System.Drawing.Point(12, 238);
            статусLabel.Name = "статусLabel";
            статусLabel.Size = new System.Drawing.Size(77, 24);
            статусLabel.TabIndex = 13;
            статусLabel.Text = "Статус:";
            // 
            // статусTextBox
            // 
            this.статусTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Статус", true));
            this.статусTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.статусTextBox.Location = new System.Drawing.Point(157, 235);
            this.статусTextBox.Name = "статусTextBox";
            this.статусTextBox.Size = new System.Drawing.Size(194, 29);
            this.статусTextBox.TabIndex = 14;
            // 
            // количество_на_складеLabel
            // 
            количество_на_складеLabel.AutoSize = true;
            количество_на_складеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            количество_на_складеLabel.Location = new System.Drawing.Point(382, 201);
            количество_на_складеLabel.Name = "количество_на_складеLabel";
            количество_на_складеLabel.Size = new System.Drawing.Size(215, 24);
            количество_на_складеLabel.TabIndex = 14;
            количество_на_складеLabel.Text = "Количество на складе:";
            // 
            // количество_на_складеTextBox
            // 
            this.количество_на_складеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Количество на складе", true));
            this.количество_на_складеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.количество_на_складеTextBox.Location = new System.Drawing.Point(603, 198);
            this.количество_на_складеTextBox.Name = "количество_на_складеTextBox";
            this.количество_на_складеTextBox.Size = new System.Drawing.Size(166, 29);
            this.количество_на_складеTextBox.TabIndex = 15;
            // 
            // фотоLabel
            // 
            фотоLabel.AutoSize = true;
            фотоLabel.Location = new System.Drawing.Point(575, 366);
            фотоLabel.Name = "фотоLabel";
            фотоLabel.Size = new System.Drawing.Size(38, 13);
            фотоLabel.TabIndex = 15;
            фотоLabel.Text = "Фото:";
            // 
            // фотоTextBox
            // 
            this.фотоTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Фото", true));
            this.фотоTextBox.Location = new System.Drawing.Point(619, 363);
            this.фотоTextBox.Name = "фотоTextBox";
            this.фотоTextBox.Size = new System.Drawing.Size(100, 20);
            this.фотоTextBox.TabIndex = 16;
            // 
            // название_категорииLabel
            // 
            название_категорииLabel.AutoSize = true;
            название_категорииLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            название_категорииLabel.Location = new System.Drawing.Point(382, 103);
            название_категорииLabel.Name = "название_категорииLabel";
            название_категорииLabel.Size = new System.Drawing.Size(110, 24);
            название_категорииLabel.TabIndex = 16;
            название_категорииLabel.Text = "Категория:";
            // 
            // название_категорииTextBox
            // 
            this.название_категорииTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Название категории", true));
            this.название_категорииTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.название_категорииTextBox.Location = new System.Drawing.Point(513, 103);
            this.название_категорииTextBox.Name = "название_категорииTextBox";
            this.название_категорииTextBox.Size = new System.Drawing.Size(172, 29);
            this.название_категорииTextBox.TabIndex = 17;
            // 
            // описание_категорииLabel
            // 
            описание_категорииLabel.AutoSize = true;
            описание_категорииLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            описание_категорииLabel.Location = new System.Drawing.Point(382, 152);
            описание_категорииLabel.Name = "описание_категорииLabel";
            описание_категорииLabel.Size = new System.Drawing.Size(203, 24);
            описание_категорииLabel.TabIndex = 17;
            описание_категорииLabel.Text = "Описание категории:";
            // 
            // описание_категорииTextBox
            // 
            this.описание_категорииTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Описание категории", true));
            this.описание_категорииTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.описание_категорииTextBox.Location = new System.Drawing.Point(603, 147);
            this.описание_категорииTextBox.Name = "описание_категорииTextBox";
            this.описание_категорииTextBox.Size = new System.Drawing.Size(166, 29);
            this.описание_категорииTextBox.TabIndex = 18;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 450);
            this.Controls.Add(описание_категорииLabel);
            this.Controls.Add(this.описание_категорииTextBox);
            this.Controls.Add(название_категорииLabel);
            this.Controls.Add(this.название_категорииTextBox);
            this.Controls.Add(фотоLabel);
            this.Controls.Add(this.фотоTextBox);
            this.Controls.Add(количество_на_складеLabel);
            this.Controls.Add(this.количество_на_складеTextBox);
            this.Controls.Add(статусLabel);
            this.Controls.Add(this.статусTextBox);
            this.Controls.Add(цена_в_суткиLabel);
            this.Controls.Add(this.цена_в_суткиTextBox);
            this.Controls.Add(описаниеLabel);
            this.Controls.Add(this.описаниеTextBox);
            this.Controls.Add(названиеLabel);
            this.Controls.Add(this.названиеTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "Form4";
            this.Text = "FitAIS | Инвентарь";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.categoriesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private SportInvDataSet sportInvDataSet;
        private System.Windows.Forms.BindingSource inventoryBindingSource;
        private SportInvDataSetTableAdapters.InventoryTableAdapter inventoryTableAdapter;
        private SportInvDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private SportInvDataSetTableAdapters.CategoriesTableAdapter categoriesTableAdapter;
        private System.Windows.Forms.BindingSource categoriesBindingSource;
        private System.Windows.Forms.BindingSource invCategBindingSource;
        private SportInvDataSetTableAdapters.InvCategTableAdapter invCategTableAdapter;
        private System.Windows.Forms.TextBox названиеTextBox;
        private System.Windows.Forms.TextBox описаниеTextBox;
        private System.Windows.Forms.TextBox цена_в_суткиTextBox;
        private System.Windows.Forms.TextBox статусTextBox;
        private System.Windows.Forms.TextBox количество_на_складеTextBox;
        private System.Windows.Forms.TextBox фотоTextBox;
        private System.Windows.Forms.TextBox название_категорииTextBox;
        private System.Windows.Forms.TextBox описание_категорииTextBox;
    }
}