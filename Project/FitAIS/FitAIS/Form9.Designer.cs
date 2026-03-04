namespace FitAIS
{
    partial class Form9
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form9));
            System.Windows.Forms.Label фИОLabel;
            System.Windows.Forms.Label дата_создания_заказаLabel1;
            System.Windows.Forms.Label дата_начала_прокатаLabel;
            System.Windows.Forms.Label дата_окончания_прокатаLabel;
            System.Windows.Forms.Label общая_стоимостьLabel;
            System.Windows.Forms.Label статус_заказаLabel;
            System.Windows.Forms.Label комментарийLabel;
            System.Windows.Forms.Label названиеLabel;
            System.Windows.Forms.Label описаниеLabel;
            System.Windows.Forms.Label название_категорииLabel;
            System.Windows.Forms.Label статусLabel;
            System.Windows.Forms.Label стоимость_позицииLabel;
            System.Windows.Forms.Label количествоLabel;
            this.sportInvDataSet = new FitAIS.SportInvDataSet();
            this.userOrderBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.userOrderTableAdapter = new FitAIS.SportInvDataSetTableAdapters.UserOrderTableAdapter();
            this.tableAdapterManager = new FitAIS.SportInvDataSetTableAdapters.TableAdapterManager();
            this.userOrderBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.userOrderBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.фИОTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.дата_создания_заказаTextBox = new System.Windows.Forms.TextBox();
            this.дата_начала_прокатаTextBox = new System.Windows.Forms.TextBox();
            this.дата_окончания_прокатаTextBox = new System.Windows.Forms.TextBox();
            this.общая_стоимостьTextBox = new System.Windows.Forms.TextBox();
            this.статус_заказаTextBox = new System.Windows.Forms.TextBox();
            this.комментарийTextBox = new System.Windows.Forms.TextBox();
            this.названиеTextBox = new System.Windows.Forms.TextBox();
            this.описаниеTextBox = new System.Windows.Forms.TextBox();
            this.название_категорииTextBox = new System.Windows.Forms.TextBox();
            this.статусTextBox = new System.Windows.Forms.TextBox();
            this.стоимость_позицииTextBox = new System.Windows.Forms.TextBox();
            this.количествоTextBox = new System.Windows.Forms.TextBox();
            фИОLabel = new System.Windows.Forms.Label();
            дата_создания_заказаLabel1 = new System.Windows.Forms.Label();
            дата_начала_прокатаLabel = new System.Windows.Forms.Label();
            дата_окончания_прокатаLabel = new System.Windows.Forms.Label();
            общая_стоимостьLabel = new System.Windows.Forms.Label();
            статус_заказаLabel = new System.Windows.Forms.Label();
            комментарийLabel = new System.Windows.Forms.Label();
            названиеLabel = new System.Windows.Forms.Label();
            описаниеLabel = new System.Windows.Forms.Label();
            название_категорииLabel = new System.Windows.Forms.Label();
            статусLabel = new System.Windows.Forms.Label();
            стоимость_позицииLabel = new System.Windows.Forms.Label();
            количествоLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userOrderBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userOrderBindingNavigator)).BeginInit();
            this.userOrderBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // sportInvDataSet
            // 
            this.sportInvDataSet.DataSetName = "SportInvDataSet";
            this.sportInvDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // userOrderBindingSource
            // 
            this.userOrderBindingSource.DataMember = "UserOrder";
            this.userOrderBindingSource.DataSource = this.sportInvDataSet;
            // 
            // userOrderTableAdapter
            // 
            this.userOrderTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.CategoriesTableAdapter = null;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.InventoryTableAdapter = null;
            this.tableAdapterManager.OrderItemsTableAdapter = null;
            this.tableAdapterManager.OrdersTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = FitAIS.SportInvDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.UsersTableAdapter = null;
            // 
            // userOrderBindingNavigator
            // 
            this.userOrderBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.userOrderBindingNavigator.BindingSource = this.userOrderBindingSource;
            this.userOrderBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.userOrderBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.userOrderBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.userOrderBindingNavigatorSaveItem});
            this.userOrderBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.userOrderBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.userOrderBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.userOrderBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.userOrderBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.userOrderBindingNavigator.Name = "userOrderBindingNavigator";
            this.userOrderBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.userOrderBindingNavigator.Size = new System.Drawing.Size(808, 25);
            this.userOrderBindingNavigator.TabIndex = 0;
            this.userOrderBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // userOrderBindingNavigatorSaveItem
            // 
            this.userOrderBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.userOrderBindingNavigatorSaveItem.Enabled = false;
            this.userOrderBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("userOrderBindingNavigatorSaveItem.Image")));
            this.userOrderBindingNavigatorSaveItem.Name = "userOrderBindingNavigatorSaveItem";
            this.userOrderBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.userOrderBindingNavigatorSaveItem.Text = "Сохранить данные";
            // 
            // фИОLabel
            // 
            фИОLabel.AutoSize = true;
            фИОLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            фИОLabel.Location = new System.Drawing.Point(12, 100);
            фИОLabel.Name = "фИОLabel";
            фИОLabel.Size = new System.Drawing.Size(59, 24);
            фИОLabel.TabIndex = 1;
            фИОLabel.Text = "ФИО:";
            // 
            // фИОTextBox
            // 
            this.фИОTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "ФИО", true));
            this.фИОTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.фИОTextBox.Location = new System.Drawing.Point(77, 97);
            this.фИОTextBox.Name = "фИОTextBox";
            this.фИОTextBox.Size = new System.Drawing.Size(208, 29);
            this.фИОTextBox.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(340, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 37);
            this.label1.TabIndex = 13;
            this.label1.Text = "Инвентарь";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(696, 28);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 32);
            this.button1.TabIndex = 12;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // дата_создания_заказаTextBox
            // 
            this.дата_создания_заказаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Дата создания заказа", true));
            this.дата_создания_заказаTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.дата_создания_заказаTextBox.Location = new System.Drawing.Point(530, 97);
            this.дата_создания_заказаTextBox.Name = "дата_создания_заказаTextBox";
            this.дата_создания_заказаTextBox.Size = new System.Drawing.Size(223, 29);
            this.дата_создания_заказаTextBox.TabIndex = 15;
            // 
            // дата_создания_заказаLabel1
            // 
            дата_создания_заказаLabel1.AutoSize = true;
            дата_создания_заказаLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            дата_создания_заказаLabel1.Location = new System.Drawing.Point(312, 97);
            дата_создания_заказаLabel1.Name = "дата_создания_заказаLabel1";
            дата_создания_заказаLabel1.Size = new System.Drawing.Size(213, 24);
            дата_создания_заказаLabel1.TabIndex = 14;
            дата_создания_заказаLabel1.Text = "Дата создания заказа:";
            // 
            // дата_начала_прокатаLabel
            // 
            дата_начала_прокатаLabel.AutoSize = true;
            дата_начала_прокатаLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            дата_начала_прокатаLabel.Location = new System.Drawing.Point(312, 140);
            дата_начала_прокатаLabel.Name = "дата_начала_прокатаLabel";
            дата_начала_прокатаLabel.Size = new System.Drawing.Size(202, 24);
            дата_начала_прокатаLabel.TabIndex = 15;
            дата_начала_прокатаLabel.Text = "Дата начала проката:";
            // 
            // дата_начала_прокатаTextBox
            // 
            this.дата_начала_прокатаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Дата начала проката", true));
            this.дата_начала_прокатаTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.дата_начала_прокатаTextBox.Location = new System.Drawing.Point(530, 140);
            this.дата_начала_прокатаTextBox.Name = "дата_начала_прокатаTextBox";
            this.дата_начала_прокатаTextBox.Size = new System.Drawing.Size(223, 29);
            this.дата_начала_прокатаTextBox.TabIndex = 16;
            // 
            // дата_окончания_прокатаLabel
            // 
            дата_окончания_прокатаLabel.AutoSize = true;
            дата_окончания_прокатаLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            дата_окончания_прокатаLabel.Location = new System.Drawing.Point(312, 178);
            дата_окончания_прокатаLabel.Name = "дата_окончания_прокатаLabel";
            дата_окончания_прокатаLabel.Size = new System.Drawing.Size(235, 24);
            дата_окончания_прокатаLabel.TabIndex = 16;
            дата_окончания_прокатаLabel.Text = "Дата окончания проката:";
            // 
            // дата_окончания_прокатаTextBox
            // 
            this.дата_окончания_прокатаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Дата окончания проката", true));
            this.дата_окончания_прокатаTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.дата_окончания_прокатаTextBox.Location = new System.Drawing.Point(546, 175);
            this.дата_окончания_прокатаTextBox.Name = "дата_окончания_прокатаTextBox";
            this.дата_окончания_прокатаTextBox.Size = new System.Drawing.Size(207, 29);
            this.дата_окончания_прокатаTextBox.TabIndex = 17;
            // 
            // общая_стоимостьLabel
            // 
            общая_стоимостьLabel.AutoSize = true;
            общая_стоимостьLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            общая_стоимостьLabel.Location = new System.Drawing.Point(317, 257);
            общая_стоимостьLabel.Name = "общая_стоимостьLabel";
            общая_стоимостьLabel.Size = new System.Drawing.Size(176, 24);
            общая_стоимостьLabel.TabIndex = 17;
            общая_стоимостьLabel.Text = "Общая стоимость:";
            // 
            // общая_стоимостьTextBox
            // 
            this.общая_стоимостьTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Общая стоимость", true));
            this.общая_стоимостьTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.общая_стоимостьTextBox.Location = new System.Drawing.Point(514, 255);
            this.общая_стоимостьTextBox.Name = "общая_стоимостьTextBox";
            this.общая_стоимостьTextBox.Size = new System.Drawing.Size(239, 29);
            this.общая_стоимостьTextBox.TabIndex = 18;
            // 
            // статус_заказаLabel
            // 
            статус_заказаLabel.AutoSize = true;
            статус_заказаLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            статус_заказаLabel.Location = new System.Drawing.Point(12, 299);
            статус_заказаLabel.Name = "статус_заказаLabel";
            статус_заказаLabel.Size = new System.Drawing.Size(141, 24);
            статус_заказаLabel.TabIndex = 18;
            статус_заказаLabel.Text = "Статус заказа:";
            // 
            // статус_заказаTextBox
            // 
            this.статус_заказаTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Статус заказа", true));
            this.статус_заказаTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.статус_заказаTextBox.Location = new System.Drawing.Point(159, 297);
            this.статус_заказаTextBox.Name = "статус_заказаTextBox";
            this.статус_заказаTextBox.Size = new System.Drawing.Size(126, 29);
            this.статус_заказаTextBox.TabIndex = 19;
            this.статус_заказаTextBox.TextChanged += new System.EventHandler(this.статус_заказаTextBox_TextChanged);
            // 
            // комментарийLabel
            // 
            комментарийLabel.AutoSize = true;
            комментарийLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            комментарийLabel.Location = new System.Drawing.Point(291, 366);
            комментарийLabel.Name = "комментарийLabel";
            комментарийLabel.Size = new System.Drawing.Size(139, 24);
            комментарийLabel.TabIndex = 19;
            комментарийLabel.Text = "Комментарий:";
            комментарийLabel.Click += new System.EventHandler(this.комментарийLabel_Click);
            // 
            // комментарийTextBox
            // 
            this.комментарийTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Комментарий", true));
            this.комментарийTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.комментарийTextBox.Location = new System.Drawing.Point(295, 395);
            this.комментарийTextBox.Multiline = true;
            this.комментарийTextBox.Name = "комментарийTextBox";
            this.комментарийTextBox.Size = new System.Drawing.Size(219, 47);
            this.комментарийTextBox.TabIndex = 20;
            // 
            // названиеLabel
            // 
            названиеLabel.AutoSize = true;
            названиеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            названиеLabel.Location = new System.Drawing.Point(12, 142);
            названиеLabel.Name = "названиеLabel";
            названиеLabel.Size = new System.Drawing.Size(102, 24);
            названиеLabel.TabIndex = 20;
            названиеLabel.Text = "Название:";
            // 
            // названиеTextBox
            // 
            this.названиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Название", true));
            this.названиеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.названиеTextBox.Location = new System.Drawing.Point(120, 137);
            this.названиеTextBox.Name = "названиеTextBox";
            this.названиеTextBox.Size = new System.Drawing.Size(165, 29);
            this.названиеTextBox.TabIndex = 21;
            // 
            // описаниеLabel
            // 
            описаниеLabel.AutoSize = true;
            описаниеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            описаниеLabel.Location = new System.Drawing.Point(17, 366);
            описаниеLabel.Name = "описаниеLabel";
            описаниеLabel.Size = new System.Drawing.Size(105, 24);
            описаниеLabel.TabIndex = 21;
            описаниеLabel.Text = "Описание:";
            // 
            // описаниеTextBox
            // 
            this.описаниеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Описание", true));
            this.описаниеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.описаниеTextBox.Location = new System.Drawing.Point(22, 395);
            this.описаниеTextBox.Multiline = true;
            this.описаниеTextBox.Name = "описаниеTextBox";
            this.описаниеTextBox.Size = new System.Drawing.Size(183, 47);
            this.описаниеTextBox.TabIndex = 22;
            // 
            // название_категорииLabel
            // 
            название_категорииLabel.AutoSize = true;
            название_категорииLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            название_категорииLabel.Location = new System.Drawing.Point(12, 180);
            название_категорииLabel.Name = "название_категорииLabel";
            название_категорииLabel.Size = new System.Drawing.Size(110, 24);
            название_категорииLabel.TabIndex = 22;
            название_категорииLabel.Text = "Категория:";
            // 
            // название_категорииTextBox
            // 
            this.название_категорииTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Название категории", true));
            this.название_категорииTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.название_категорииTextBox.Location = new System.Drawing.Point(140, 175);
            this.название_категорииTextBox.Name = "название_категорииTextBox";
            this.название_категорииTextBox.Size = new System.Drawing.Size(145, 29);
            this.название_категорииTextBox.TabIndex = 23;
            this.название_категорииTextBox.TextChanged += new System.EventHandler(this.название_категорииTextBox_TextChanged);
            // 
            // статусLabel
            // 
            статусLabel.AutoSize = true;
            статусLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            статусLabel.Location = new System.Drawing.Point(12, 260);
            статусLabel.Name = "статусLabel";
            статусLabel.Size = new System.Drawing.Size(77, 24);
            статусLabel.TabIndex = 23;
            статусLabel.Text = "Статус:";
            // 
            // статусTextBox
            // 
            this.статусTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Статус", true));
            this.статусTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.статусTextBox.Location = new System.Drawing.Point(95, 257);
            this.статусTextBox.Name = "статусTextBox";
            this.статусTextBox.Size = new System.Drawing.Size(190, 29);
            this.статусTextBox.TabIndex = 24;
            // 
            // стоимость_позицииLabel
            // 
            стоимость_позицииLabel.AutoSize = true;
            стоимость_позицииLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            стоимость_позицииLabel.Location = new System.Drawing.Point(312, 216);
            стоимость_позицииLabel.Name = "стоимость_позицииLabel";
            стоимость_позицииLabel.Size = new System.Drawing.Size(196, 24);
            стоимость_позицииLabel.TabIndex = 25;
            стоимость_позицииLabel.Text = "Стоимость позиции:";
            // 
            // стоимость_позицииTextBox
            // 
            this.стоимость_позицииTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Стоимость позиции", true));
            this.стоимость_позицииTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.стоимость_позицииTextBox.Location = new System.Drawing.Point(514, 213);
            this.стоимость_позицииTextBox.Name = "стоимость_позицииTextBox";
            this.стоимость_позицииTextBox.Size = new System.Drawing.Size(239, 29);
            this.стоимость_позицииTextBox.TabIndex = 26;
            // 
            // количествоLabel
            // 
            количествоLabel.AutoSize = true;
            количествоLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            количествоLabel.Location = new System.Drawing.Point(12, 216);
            количествоLabel.Name = "количествоLabel";
            количествоLabel.Size = new System.Drawing.Size(122, 24);
            количествоLabel.TabIndex = 27;
            количествоLabel.Text = "Количество:";
            // 
            // количествоTextBox
            // 
            this.количествоTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.userOrderBindingSource, "Количество", true));
            this.количествоTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.количествоTextBox.Location = new System.Drawing.Point(140, 213);
            this.количествоTextBox.Name = "количествоTextBox";
            this.количествоTextBox.Size = new System.Drawing.Size(145, 29);
            this.количествоTextBox.TabIndex = 28;
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(808, 533);
            this.Controls.Add(количествоLabel);
            this.Controls.Add(this.количествоTextBox);
            this.Controls.Add(стоимость_позицииLabel);
            this.Controls.Add(this.стоимость_позицииTextBox);
            this.Controls.Add(статусLabel);
            this.Controls.Add(this.статусTextBox);
            this.Controls.Add(название_категорииLabel);
            this.Controls.Add(this.название_категорииTextBox);
            this.Controls.Add(описаниеLabel);
            this.Controls.Add(this.описаниеTextBox);
            this.Controls.Add(названиеLabel);
            this.Controls.Add(this.названиеTextBox);
            this.Controls.Add(комментарийLabel);
            this.Controls.Add(this.комментарийTextBox);
            this.Controls.Add(статус_заказаLabel);
            this.Controls.Add(this.статус_заказаTextBox);
            this.Controls.Add(общая_стоимостьLabel);
            this.Controls.Add(this.общая_стоимостьTextBox);
            this.Controls.Add(дата_окончания_прокатаLabel);
            this.Controls.Add(this.дата_окончания_прокатаTextBox);
            this.Controls.Add(дата_начала_прокатаLabel);
            this.Controls.Add(this.дата_начала_прокатаTextBox);
            this.Controls.Add(дата_создания_заказаLabel1);
            this.Controls.Add(this.дата_создания_заказаTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(фИОLabel);
            this.Controls.Add(this.фИОTextBox);
            this.Controls.Add(this.userOrderBindingNavigator);
            this.Name = "Form9";
            this.Text = "Form9";
            this.Load += new System.EventHandler(this.Form9_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userOrderBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userOrderBindingNavigator)).EndInit();
            this.userOrderBindingNavigator.ResumeLayout(false);
            this.userOrderBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private SportInvDataSet sportInvDataSet;
        private System.Windows.Forms.BindingSource userOrderBindingSource;
        private SportInvDataSetTableAdapters.UserOrderTableAdapter userOrderTableAdapter;
        private SportInvDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator userOrderBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton userOrderBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox фИОTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox дата_создания_заказаTextBox;
        private System.Windows.Forms.TextBox дата_начала_прокатаTextBox;
        private System.Windows.Forms.TextBox дата_окончания_прокатаTextBox;
        private System.Windows.Forms.TextBox общая_стоимостьTextBox;
        private System.Windows.Forms.TextBox статус_заказаTextBox;
        private System.Windows.Forms.TextBox комментарийTextBox;
        private System.Windows.Forms.TextBox названиеTextBox;
        private System.Windows.Forms.TextBox описаниеTextBox;
        private System.Windows.Forms.TextBox название_категорииTextBox;
        private System.Windows.Forms.TextBox статусTextBox;
        private System.Windows.Forms.TextBox стоимость_позицииTextBox;
        private System.Windows.Forms.TextBox количествоTextBox;
    }
}