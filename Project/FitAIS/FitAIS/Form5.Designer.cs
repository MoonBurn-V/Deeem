namespace FitAIS
{
    partial class Form5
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
            System.Windows.Forms.Label название_категорииLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            System.Windows.Forms.Label label2;
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.sportInvDataSet = new FitAIS.SportInvDataSet();
            this.invCategBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.invCategTableAdapter = new FitAIS.SportInvDataSetTableAdapters.InvCategTableAdapter();
            this.tableAdapterManager = new FitAIS.SportInvDataSetTableAdapters.TableAdapterManager();
            this.invCategBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.invCategBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.названиеTextBox = new System.Windows.Forms.TextBox();
            this.описаниеTextBox = new System.Windows.Forms.TextBox();
            this.цена_в_суткиTextBox = new System.Windows.Forms.TextBox();
            this.статусTextBox = new System.Windows.Forms.TextBox();
            this.количество_на_складеTextBox = new System.Windows.Forms.TextBox();
            this.название_категорииTextBox = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.doOrder = new System.Windows.Forms.Button();
            this.labelNumber = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.dateStart = new System.Windows.Forms.DateTimePicker();
            this.dateEnd = new System.Windows.Forms.DateTimePicker();
            this.lblEnd = new System.Windows.Forms.Label();
            this.numericQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblNumb = new System.Windows.Forms.Label();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.lblШТ = new System.Windows.Forms.Label();
            названиеLabel = new System.Windows.Forms.Label();
            описаниеLabel = new System.Windows.Forms.Label();
            цена_в_суткиLabel = new System.Windows.Forms.Label();
            статусLabel = new System.Windows.Forms.Label();
            название_категорииLabel = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingNavigator)).BeginInit();
            this.invCategBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // названиеLabel
            // 
            названиеLabel.AutoSize = true;
            названиеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            названиеLabel.Location = new System.Drawing.Point(12, 126);
            названиеLabel.Name = "названиеLabel";
            названиеLabel.Size = new System.Drawing.Size(102, 24);
            названиеLabel.TabIndex = 12;
            названиеLabel.Text = "Название:";
            // 
            // описаниеLabel
            // 
            описаниеLabel.AutoSize = true;
            описаниеLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            описаниеLabel.Location = new System.Drawing.Point(9, 247);
            описаниеLabel.Name = "описаниеLabel";
            описаниеLabel.Size = new System.Drawing.Size(105, 24);
            описаниеLabel.TabIndex = 13;
            описаниеLabel.Text = "Описание:";
            описаниеLabel.Click += new System.EventHandler(this.описаниеLabel_Click);
            // 
            // цена_в_суткиLabel
            // 
            цена_в_суткиLabel.AutoSize = true;
            цена_в_суткиLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            цена_в_суткиLabel.Location = new System.Drawing.Point(12, 164);
            цена_в_суткиLabel.Name = "цена_в_суткиLabel";
            цена_в_суткиLabel.Size = new System.Drawing.Size(129, 24);
            цена_в_суткиLabel.TabIndex = 14;
            цена_в_суткиLabel.Text = "Цена в сутки:";
            цена_в_суткиLabel.Click += new System.EventHandler(this.цена_в_суткиLabel_Click);
            // 
            // статусLabel
            // 
            статусLabel.AutoSize = true;
            статусLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            статусLabel.Location = new System.Drawing.Point(12, 202);
            статусLabel.Name = "статусLabel";
            статусLabel.Size = new System.Drawing.Size(77, 24);
            статусLabel.TabIndex = 15;
            статусLabel.Text = "Статус:";
            // 
            // название_категорииLabel
            // 
            название_категорииLabel.AutoSize = true;
            название_категорииLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            название_категорииLabel.Location = new System.Drawing.Point(418, 123);
            название_категорииLabel.Name = "название_категорииLabel";
            название_категорииLabel.Size = new System.Drawing.Size(110, 24);
            название_категорииLabel.TabIndex = 18;
            название_категорииLabel.Text = "Категория:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(360, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 37);
            this.label1.TabIndex = 11;
            this.label1.Text = "Инвентарь";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(757, 569);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 32);
            this.button1.TabIndex = 10;
            this.button1.Text = "Назад";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // sportInvDataSet
            // 
            this.sportInvDataSet.DataSetName = "SportInvDataSet";
            this.sportInvDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // invCategBindingNavigator
            // 
            this.invCategBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.invCategBindingNavigator.BindingSource = this.invCategBindingSource;
            this.invCategBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.invCategBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.invCategBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.invCategBindingNavigatorSaveItem});
            this.invCategBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.invCategBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.invCategBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.invCategBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.invCategBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.invCategBindingNavigator.Name = "invCategBindingNavigator";
            this.invCategBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.invCategBindingNavigator.Size = new System.Drawing.Size(861, 25);
            this.invCategBindingNavigator.TabIndex = 12;
            this.invCategBindingNavigator.Text = "bindingNavigator1";
            this.invCategBindingNavigator.RefreshItems += new System.EventHandler(this.invCategBindingNavigator_RefreshItems);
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
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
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
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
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
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // invCategBindingNavigatorSaveItem
            // 
            this.invCategBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.invCategBindingNavigatorSaveItem.Enabled = false;
            this.invCategBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("invCategBindingNavigatorSaveItem.Image")));
            this.invCategBindingNavigatorSaveItem.Name = "invCategBindingNavigatorSaveItem";
            this.invCategBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.invCategBindingNavigatorSaveItem.Text = "Сохранить данные";
            // 
            // названиеTextBox
            // 
            this.названиеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Название", true));
            this.названиеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.названиеTextBox.Location = new System.Drawing.Point(147, 123);
            this.названиеTextBox.Name = "названиеTextBox";
            this.названиеTextBox.Size = new System.Drawing.Size(244, 29);
            this.названиеTextBox.TabIndex = 13;
            this.названиеTextBox.TextChanged += new System.EventHandler(this.названиеTextBox_TextChanged);
            // 
            // описаниеTextBox
            // 
            this.описаниеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Описание", true));
            this.описаниеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.описаниеTextBox.Location = new System.Drawing.Point(12, 274);
            this.описаниеTextBox.Multiline = true;
            this.описаниеTextBox.Name = "описаниеTextBox";
            this.описаниеTextBox.Size = new System.Drawing.Size(379, 75);
            this.описаниеTextBox.TabIndex = 14;
            this.описаниеTextBox.TextChanged += new System.EventHandler(this.описаниеTextBox_TextChanged);
            // 
            // цена_в_суткиTextBox
            // 
            this.цена_в_суткиTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Цена в сутки", true));
            this.цена_в_суткиTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.цена_в_суткиTextBox.Location = new System.Drawing.Point(147, 161);
            this.цена_в_суткиTextBox.Name = "цена_в_суткиTextBox";
            this.цена_в_суткиTextBox.Size = new System.Drawing.Size(146, 29);
            this.цена_в_суткиTextBox.TabIndex = 15;
            // 
            // статусTextBox
            // 
            this.статусTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Статус", true));
            this.статусTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.статусTextBox.Location = new System.Drawing.Point(147, 202);
            this.статусTextBox.Name = "статусTextBox";
            this.статусTextBox.Size = new System.Drawing.Size(244, 29);
            this.статусTextBox.TabIndex = 16;
            this.статусTextBox.TextChanged += new System.EventHandler(this.статусTextBox_TextChanged);
            // 
            // количество_на_складеTextBox
            // 
            this.количество_на_складеTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Количество на складе", true));
            this.количество_на_складеTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.количество_на_складеTextBox.Location = new System.Drawing.Point(630, 163);
            this.количество_на_складеTextBox.Name = "количество_на_складеTextBox";
            this.количество_на_складеTextBox.Size = new System.Drawing.Size(156, 29);
            this.количество_на_складеTextBox.TabIndex = 17;
            this.количество_на_складеTextBox.TextChanged += new System.EventHandler(this.количество_на_складеTextBox_TextChanged);
            // 
            // название_категорииTextBox
            // 
            this.название_категорииTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.invCategBindingSource, "Название категории", true));
            this.название_категорииTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.название_категорииTextBox.Location = new System.Drawing.Point(534, 123);
            this.название_категорииTextBox.Name = "название_категорииTextBox";
            this.название_категорииTextBox.Size = new System.Drawing.Size(310, 29);
            this.название_категорииTextBox.TabIndex = 19;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(422, 218);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(422, 279);
            this.pictureBox1.TabIndex = 20;
            this.pictureBox1.TabStop = false;
            // 
            // doOrder
            // 
            this.doOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.doOrder.Location = new System.Drawing.Point(734, 513);
            this.doOrder.Name = "doOrder";
            this.doOrder.Size = new System.Drawing.Size(115, 32);
            this.doOrder.TabIndex = 21;
            this.doOrder.Text = "Заказать";
            this.doOrder.UseVisualStyleBackColor = true;
            this.doOrder.Click += new System.EventHandler(this.doOrder_Click);
            // 
            // labelNumber
            // 
            this.labelNumber.AutoSize = true;
            this.labelNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNumber.Location = new System.Drawing.Point(418, 168);
            this.labelNumber.Name = "labelNumber";
            this.labelNumber.Size = new System.Drawing.Size(210, 24);
            this.labelNumber.TabIndex = 22;
            this.labelNumber.Text = "Количество на складе";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            label2.Location = new System.Drawing.Point(299, 163);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(22, 24);
            label2.TabIndex = 23;
            label2.Text = "Р";
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStart.Location = new System.Drawing.Point(13, 374);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(197, 24);
            this.lblStart.TabIndex = 25;
            this.lblStart.Text = "Дата начала проката";
            // 
            // dateStart
            // 
            this.dateStart.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateStart.Location = new System.Drawing.Point(216, 374);
            this.dateStart.Name = "dateStart";
            this.dateStart.Size = new System.Drawing.Size(200, 29);
            this.dateStart.TabIndex = 26;
            // 
            // dateEnd
            // 
            this.dateEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateEnd.Location = new System.Drawing.Point(215, 417);
            this.dateEnd.Name = "dateEnd";
            this.dateEnd.Size = new System.Drawing.Size(200, 29);
            this.dateEnd.TabIndex = 28;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEnd.Location = new System.Drawing.Point(12, 417);
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.Size = new System.Drawing.Size(188, 24);
            this.lblEnd.TabIndex = 27;
            this.lblEnd.Text = "Дата конца проката";
            // 
            // numericQuantity
            // 
            this.numericQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numericQuantity.Location = new System.Drawing.Point(236, 461);
            this.numericQuantity.Name = "numericQuantity";
            this.numericQuantity.Size = new System.Drawing.Size(120, 29);
            this.numericQuantity.TabIndex = 29;
            // 
            // lblNumb
            // 
            this.lblNumb.AutoSize = true;
            this.lblNumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblNumb.Location = new System.Drawing.Point(12, 461);
            this.lblNumb.Name = "lblNumb";
            this.lblNumb.Size = new System.Drawing.Size(218, 24);
            this.lblNumb.TabIndex = 30;
            this.lblNumb.Text = "Количество инвентаря";
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCreateOrder.Location = new System.Drawing.Point(12, 498);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(115, 32);
            this.btnCreateOrder.TabIndex = 31;
            this.btnCreateOrder.Text = "Оформить";
            this.btnCreateOrder.UseVisualStyleBackColor = true;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            // 
            // lblШТ
            // 
            this.lblШТ.AutoSize = true;
            this.lblШТ.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblШТ.Location = new System.Drawing.Point(792, 168);
            this.lblШТ.Name = "lblШТ";
            this.lblШТ.Size = new System.Drawing.Size(34, 24);
            this.lblШТ.TabIndex = 32;
            this.lblШТ.Text = "шт";
            this.lblШТ.Click += new System.EventHandler(this.lblШТ_Click);
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 613);
            this.Controls.Add(this.lblШТ);
            this.Controls.Add(this.btnCreateOrder);
            this.Controls.Add(this.lblNumb);
            this.Controls.Add(this.numericQuantity);
            this.Controls.Add(this.dateEnd);
            this.Controls.Add(this.lblEnd);
            this.Controls.Add(this.dateStart);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(label2);
            this.Controls.Add(this.labelNumber);
            this.Controls.Add(this.doOrder);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(название_категорииLabel);
            this.Controls.Add(this.название_категорииTextBox);
            this.Controls.Add(this.количество_на_складеTextBox);
            this.Controls.Add(статусLabel);
            this.Controls.Add(this.статусTextBox);
            this.Controls.Add(цена_в_суткиLabel);
            this.Controls.Add(this.цена_в_суткиTextBox);
            this.Controls.Add(описаниеLabel);
            this.Controls.Add(this.описаниеTextBox);
            this.Controls.Add(названиеLabel);
            this.Controls.Add(this.названиеTextBox);
            this.Controls.Add(this.invCategBindingNavigator);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Name = "Form5";
            this.Text = "FitAIS | Инвентарь";
            this.Load += new System.EventHandler(this.Form5_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sportInvDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.invCategBindingNavigator)).EndInit();
            this.invCategBindingNavigator.ResumeLayout(false);
            this.invCategBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private SportInvDataSet sportInvDataSet;
        private System.Windows.Forms.BindingSource invCategBindingSource;
        private SportInvDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator invCategBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton invCategBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox названиеTextBox;
        private System.Windows.Forms.TextBox описаниеTextBox;
        private System.Windows.Forms.TextBox цена_в_суткиTextBox;
        private System.Windows.Forms.TextBox статусTextBox;
        private System.Windows.Forms.TextBox количество_на_складеTextBox;
        private System.Windows.Forms.TextBox название_категорииTextBox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button doOrder;
        private System.Windows.Forms.Label labelNumber;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.DateTimePicker dateStart;
        private System.Windows.Forms.DateTimePicker dateEnd;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.NumericUpDown numericQuantity;
        private System.Windows.Forms.Label lblNumb;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Label lblШТ;
        public SportInvDataSetTableAdapters.InvCategTableAdapter invCategTableAdapter;
    }
}