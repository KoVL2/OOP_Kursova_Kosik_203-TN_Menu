namespace Kursova_Kosik
{
    partial class Menu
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.hudStrip = new System.Windows.Forms.MenuStrip();
            this.hudFile = new System.Windows.Forms.ToolStripMenuItem();
            this.hudNew = new System.Windows.Forms.ToolStripMenuItem();
            this.hudOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.hudSave = new System.Windows.Forms.ToolStripMenuItem();
            this.hudSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.hudExit = new System.Windows.Forms.ToolStripMenuItem();
            this.hudProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.hudAdd = new System.Windows.Forms.ToolStripMenuItem();
            this.hudDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.hudEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.hudSortName = new System.Windows.Forms.ToolStripMenuItem();
            this.hudSortPrice = new System.Windows.Forms.ToolStripMenuItem();
            this.hudFind = new System.Windows.Forms.ToolStripMenuItem();
            this.hudcategories = new System.Windows.Forms.ToolStripMenuItem();
            this.hudEverything = new System.Windows.Forms.ToolStripMenuItem();
            this.hudFirstdish = new System.Windows.Forms.ToolStripMenuItem();
            this.hudSeconddish = new System.Windows.Forms.ToolStripMenuItem();
            this.hudDessert = new System.Windows.Forms.ToolStripMenuItem();
            this.hudDrinks = new System.Windows.Forms.ToolStripMenuItem();
            this.hudHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.hudAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.hudInstrucrion = new System.Windows.Forms.ToolStripMenuItem();
            this.lblMenu = new System.Windows.Forms.Label();
            this.lblSort = new System.Windows.Forms.Label();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnFirstdish = new System.Windows.Forms.Button();
            this.btnSeconddish = new System.Windows.Forms.Button();
            this.btnDessert = new System.Windows.Forms.Button();
            this.btnDrinks = new System.Windows.Forms.Button();
            this.cmbName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbPrice = new System.Windows.Forms.ComboBox();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.lblAdd = new System.Windows.Forms.Label();
            this.lblAdd2 = new System.Windows.Forms.Label();
            this.txtForName = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnReset2 = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtForPrice = new System.Windows.Forms.TextBox();
            this.txtForUnit = new System.Windows.Forms.TextBox();
            this.cmbForCategory = new System.Windows.Forms.ComboBox();
            this.hudStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // hudStrip
            // 
            this.hudStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.hudStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hudFile,
            this.hudProperties,
            this.hudcategories,
            this.hudHelp});
            this.hudStrip.Location = new System.Drawing.Point(0, 0);
            this.hudStrip.Name = "hudStrip";
            this.hudStrip.Size = new System.Drawing.Size(860, 24);
            this.hudStrip.TabIndex = 0;
            this.hudStrip.Text = "menuStrip1";
            // 
            // hudFile
            // 
            this.hudFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hudNew,
            this.hudOpen,
            this.hudSave,
            this.hudSaveAs,
            this.hudExit});
            this.hudFile.Name = "hudFile";
            this.hudFile.Size = new System.Drawing.Size(48, 20);
            this.hudFile.Text = "Файл";
            // 
            // hudNew
            // 
            this.hudNew.Name = "hudNew";
            this.hudNew.Size = new System.Drawing.Size(139, 22);
            this.hudNew.Text = "Новий";
            this.hudNew.Click += new System.EventHandler(this.hudNew_Click);
            // 
            // hudOpen
            // 
            this.hudOpen.Name = "hudOpen";
            this.hudOpen.Size = new System.Drawing.Size(139, 22);
            this.hudOpen.Text = "Відкрити";
            this.hudOpen.Click += new System.EventHandler(this.hudOpen_Click);
            // 
            // hudSave
            // 
            this.hudSave.Name = "hudSave";
            this.hudSave.Size = new System.Drawing.Size(139, 22);
            this.hudSave.Text = "Зберегти";
            this.hudSave.Click += new System.EventHandler(this.hudSave_Click);
            // 
            // hudSaveAs
            // 
            this.hudSaveAs.Name = "hudSaveAs";
            this.hudSaveAs.Size = new System.Drawing.Size(139, 22);
            this.hudSaveAs.Text = "Зберегти як";
            this.hudSaveAs.Click += new System.EventHandler(this.hudSaveAs_Click);
            // 
            // hudExit
            // 
            this.hudExit.Name = "hudExit";
            this.hudExit.Size = new System.Drawing.Size(139, 22);
            this.hudExit.Text = "Вихід";
            this.hudExit.Click += new System.EventHandler(this.hudExit_Click);
            // 
            // hudProperties
            // 
            this.hudProperties.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hudAdd,
            this.hudDelete,
            this.hudEdit,
            this.hudSortName,
            this.hudSortPrice,
            this.hudFind});
            this.hudProperties.Name = "hudProperties";
            this.hudProperties.Size = new System.Drawing.Size(59, 20);
            this.hudProperties.Text = "Правка";
            // 
            // hudAdd
            // 
            this.hudAdd.Name = "hudAdd";
            this.hudAdd.Size = new System.Drawing.Size(189, 22);
            this.hudAdd.Text = "Додати страву";
            this.hudAdd.Click += new System.EventHandler(this.hudAdd_Click);
            // 
            // hudDelete
            // 
            this.hudDelete.Name = "hudDelete";
            this.hudDelete.Size = new System.Drawing.Size(189, 22);
            this.hudDelete.Text = "Видалити вибрану";
            this.hudDelete.Click += new System.EventHandler(this.hudDelete_Click);
            // 
            // hudEdit
            // 
            this.hudEdit.Name = "hudEdit";
            this.hudEdit.Size = new System.Drawing.Size(189, 22);
            this.hudEdit.Text = "Редагувати";
            this.hudEdit.Click += new System.EventHandler(this.hudEdit_Click);
            // 
            // hudSortName
            // 
            this.hudSortName.Name = "hudSortName";
            this.hudSortName.Size = new System.Drawing.Size(189, 22);
            this.hudSortName.Text = "Сортувати за назвою";
            this.hudSortName.Click += new System.EventHandler(this.hudSortName_Click);
            // 
            // hudSortPrice
            // 
            this.hudSortPrice.Name = "hudSortPrice";
            this.hudSortPrice.Size = new System.Drawing.Size(189, 22);
            this.hudSortPrice.Text = "Сортувати за ціною";
            this.hudSortPrice.Click += new System.EventHandler(this.hudSortPrice_Click);
            // 
            // hudFind
            // 
            this.hudFind.Name = "hudFind";
            this.hudFind.Size = new System.Drawing.Size(189, 22);
            this.hudFind.Text = "Знайти страву";
            this.hudFind.Click += new System.EventHandler(this.hudFind_Click);
            // 
            // hudcategories
            // 
            this.hudcategories.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hudEverything,
            this.hudFirstdish,
            this.hudSeconddish,
            this.hudDessert,
            this.hudDrinks});
            this.hudcategories.Name = "hudcategories";
            this.hudcategories.Size = new System.Drawing.Size(68, 20);
            this.hudcategories.Text = "Категорії";
            // 
            // hudEverything
            // 
            this.hudEverything.Name = "hudEverything";
            this.hudEverything.Size = new System.Drawing.Size(150, 22);
            this.hudEverything.Text = "Всі страви";
            this.hudEverything.Click += new System.EventHandler(this.hudEverything_Click);
            // 
            // hudFirstdish
            // 
            this.hudFirstdish.Name = "hudFirstdish";
            this.hudFirstdish.Size = new System.Drawing.Size(150, 22);
            this.hudFirstdish.Text = "Перші страви";
            this.hudFirstdish.Click += new System.EventHandler(this.hudFirstdish_Click);
            // 
            // hudSeconddish
            // 
            this.hudSeconddish.Name = "hudSeconddish";
            this.hudSeconddish.Size = new System.Drawing.Size(150, 22);
            this.hudSeconddish.Text = "Другі страви";
            this.hudSeconddish.Click += new System.EventHandler(this.hudSeconddish_Click);
            // 
            // hudDessert
            // 
            this.hudDessert.Name = "hudDessert";
            this.hudDessert.Size = new System.Drawing.Size(150, 22);
            this.hudDessert.Text = "Десерти";
            this.hudDessert.Click += new System.EventHandler(this.hudDessert_Click);
            // 
            // hudDrinks
            // 
            this.hudDrinks.Name = "hudDrinks";
            this.hudDrinks.Size = new System.Drawing.Size(150, 22);
            this.hudDrinks.Text = "Напої";
            this.hudDrinks.Click += new System.EventHandler(this.hudDrinks_Click);
            // 
            // hudHelp
            // 
            this.hudHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hudAbout,
            this.hudInstrucrion});
            this.hudHelp.Name = "hudHelp";
            this.hudHelp.Size = new System.Drawing.Size(75, 20);
            this.hudHelp.Text = "Допомога";
            // 
            // hudAbout
            // 
            this.hudAbout.Name = "hudAbout";
            this.hudAbout.Size = new System.Drawing.Size(154, 22);
            this.hudAbout.Text = "Про програму";
            this.hudAbout.Click += new System.EventHandler(this.hudAbout_Click);
            // 
            // hudInstrucrion
            // 
            this.hudInstrucrion.Name = "hudInstrucrion";
            this.hudInstrucrion.Size = new System.Drawing.Size(154, 22);
            this.hudInstrucrion.Text = "Інструкція";
            this.hudInstrucrion.Click += new System.EventHandler(this.hudHelp_Click);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblMenu.Location = new System.Drawing.Point(12, 35);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(202, 20);
            this.lblMenu.TabIndex = 1;
            this.lblMenu.Text = "Меню нашого закладу:";
            // 
            // lblSort
            // 
            this.lblSort.AutoSize = true;
            this.lblSort.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblSort.Location = new System.Drawing.Point(617, 35);
            this.lblSort.Name = "lblSort";
            this.lblSort.Size = new System.Drawing.Size(128, 18);
            this.lblSort.TabIndex = 2;
            this.lblSort.Text = "Сортування за:";
            // 
            // btnSort
            // 
            this.btnSort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSort.Location = new System.Drawing.Point(681, 84);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(75, 23);
            this.btnSort.TabIndex = 3;
            this.btnSort.Text = "Сортувати";
            this.btnSort.UseVisualStyleBackColor = false;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnReset.Location = new System.Drawing.Point(384, 71);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(87, 30);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "Скинути";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnFirstdish
            // 
            this.btnFirstdish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnFirstdish.Location = new System.Drawing.Point(12, 71);
            this.btnFirstdish.Name = "btnFirstdish";
            this.btnFirstdish.Size = new System.Drawing.Size(87, 30);
            this.btnFirstdish.TabIndex = 6;
            this.btnFirstdish.Text = "Перші страви";
            this.btnFirstdish.UseVisualStyleBackColor = false;
            this.btnFirstdish.Click += new System.EventHandler(this.btnFirstdish_Click);
            // 
            // btnSeconddish
            // 
            this.btnSeconddish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSeconddish.Location = new System.Drawing.Point(105, 71);
            this.btnSeconddish.Name = "btnSeconddish";
            this.btnSeconddish.Size = new System.Drawing.Size(87, 30);
            this.btnSeconddish.TabIndex = 7;
            this.btnSeconddish.Text = "Другі страви";
            this.btnSeconddish.UseVisualStyleBackColor = false;
            this.btnSeconddish.Click += new System.EventHandler(this.btnSeconddish_Click);
            // 
            // btnDessert
            // 
            this.btnDessert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnDessert.Location = new System.Drawing.Point(198, 71);
            this.btnDessert.Name = "btnDessert";
            this.btnDessert.Size = new System.Drawing.Size(87, 30);
            this.btnDessert.TabIndex = 8;
            this.btnDessert.Text = "Десерти";
            this.btnDessert.UseVisualStyleBackColor = false;
            this.btnDessert.Click += new System.EventHandler(this.btnDessert_Click);
            // 
            // btnDrinks
            // 
            this.btnDrinks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnDrinks.Location = new System.Drawing.Point(291, 71);
            this.btnDrinks.Name = "btnDrinks";
            this.btnDrinks.Size = new System.Drawing.Size(87, 30);
            this.btnDrinks.TabIndex = 9;
            this.btnDrinks.Text = "Напої";
            this.btnDrinks.UseVisualStyleBackColor = false;
            this.btnDrinks.Click += new System.EventHandler(this.btnDrinks_Click);
            // 
            // cmbName
            // 
            this.cmbName.FormattingEnabled = true;
            this.cmbName.Items.AddRange(new object[] {
            "Від А до Я",
            "Від Я до А"});
            this.cmbName.Location = new System.Drawing.Point(551, 57);
            this.cmbName.Name = "cmbName";
            this.cmbName.Size = new System.Drawing.Size(75, 21);
            this.cmbName.TabIndex = 10;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(483, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Назвою:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(638, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Ціною:";
            // 
            // cmbPrice
            // 
            this.cmbPrice.FormattingEnabled = true;
            this.cmbPrice.Items.AddRange(new object[] {
            "Від дешевих до дорогих",
            "Від дорогих до дешевих"});
            this.cmbPrice.Location = new System.Drawing.Point(692, 57);
            this.cmbPrice.Name = "cmbPrice";
            this.cmbPrice.Size = new System.Drawing.Size(145, 21);
            this.cmbPrice.TabIndex = 13;
            // 
            // dgvMenu
            // 
            this.dgvMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMenu.Location = new System.Drawing.Point(12, 107);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.Size = new System.Drawing.Size(599, 370);
            this.dgvMenu.TabIndex = 14;
            this.dgvMenu.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMenu_CellDoubleClick);
            // 
            // lblAdd
            // 
            this.lblAdd.AutoSize = true;
            this.lblAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAdd.Location = new System.Drawing.Point(617, 119);
            this.lblAdd.Name = "lblAdd";
            this.lblAdd.Size = new System.Drawing.Size(194, 18);
            this.lblAdd.TabIndex = 15;
            this.lblAdd.Text = "Додавання нових страв";
            // 
            // lblAdd2
            // 
            this.lblAdd2.AutoSize = true;
            this.lblAdd2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAdd2.Location = new System.Drawing.Point(617, 146);
            this.lblAdd2.Name = "lblAdd2";
            this.lblAdd2.Size = new System.Drawing.Size(191, 16);
            this.lblAdd2.TabIndex = 16;
            this.lblAdd2.Text = "Напишіть, що хочете додати:";
            // 
            // txtForName
            // 
            this.txtForName.Location = new System.Drawing.Point(620, 174);
            this.txtForName.Name = "txtForName";
            this.txtForName.Size = new System.Drawing.Size(113, 20);
            this.txtForName.TabIndex = 17;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAdd.Location = new System.Drawing.Point(617, 291);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 18;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnReset2
            // 
            this.btnReset2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnReset2.Location = new System.Drawing.Point(773, 84);
            this.btnReset2.Name = "btnReset2";
            this.btnReset2.Size = new System.Drawing.Size(75, 23);
            this.btnReset2.TabIndex = 19;
            this.btnReset2.Text = "Скинути";
            this.btnReset2.UseVisualStyleBackColor = false;
            this.btnReset2.Click += new System.EventHandler(this.btnReset2_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnEdit.Location = new System.Drawing.Point(698, 291);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 20;
            this.btnEdit.Text = "Редагувати";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnDelete.Location = new System.Drawing.Point(779, 291);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 21;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtForPrice
            // 
            this.txtForPrice.Location = new System.Drawing.Point(620, 227);
            this.txtForPrice.Name = "txtForPrice";
            this.txtForPrice.Size = new System.Drawing.Size(113, 20);
            this.txtForPrice.TabIndex = 23;
            // 
            // txtForUnit
            // 
            this.txtForUnit.Location = new System.Drawing.Point(620, 253);
            this.txtForUnit.Name = "txtForUnit";
            this.txtForUnit.Size = new System.Drawing.Size(113, 20);
            this.txtForUnit.TabIndex = 24;
            // 
            // cmbForCategory
            // 
            this.cmbForCategory.FormattingEnabled = true;
            this.cmbForCategory.Items.AddRange(new object[] {
            "Перші страви",
            "Другі страви",
            "Десерти",
            "Напої"});
            this.cmbForCategory.Location = new System.Drawing.Point(620, 200);
            this.cmbForCategory.Name = "cmbForCategory";
            this.cmbForCategory.Size = new System.Drawing.Size(113, 21);
            this.cmbForCategory.TabIndex = 25;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(860, 489);
            this.Controls.Add(this.cmbForCategory);
            this.Controls.Add(this.txtForUnit);
            this.Controls.Add(this.txtForPrice);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnReset2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtForName);
            this.Controls.Add(this.lblAdd2);
            this.Controls.Add(this.lblAdd);
            this.Controls.Add(this.dgvMenu);
            this.Controls.Add(this.cmbPrice);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbName);
            this.Controls.Add(this.btnDrinks);
            this.Controls.Add(this.btnDessert);
            this.Controls.Add(this.btnSeconddish);
            this.Controls.Add(this.btnFirstdish);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.lblSort);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.hudStrip);
            this.MainMenuStrip = this.hudStrip;
            this.Name = "Menu";
            this.Text = "Курсова робота Косік 203-ТН ";
            this.hudStrip.ResumeLayout(false);
            this.hudStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip hudStrip;
        private System.Windows.Forms.ToolStripMenuItem hudFile;
        private System.Windows.Forms.ToolStripMenuItem hudNew;
        private System.Windows.Forms.ToolStripMenuItem hudOpen;
        private System.Windows.Forms.ToolStripMenuItem hudSave;
        private System.Windows.Forms.ToolStripMenuItem hudSaveAs;
        private System.Windows.Forms.ToolStripMenuItem hudExit;
        private System.Windows.Forms.ToolStripMenuItem hudProperties;
        private System.Windows.Forms.ToolStripMenuItem hudAdd;
        private System.Windows.Forms.ToolStripMenuItem hudDelete;
        private System.Windows.Forms.ToolStripMenuItem hudEdit;
        private System.Windows.Forms.ToolStripMenuItem hudSortName;
        private System.Windows.Forms.ToolStripMenuItem hudSortPrice;
        private System.Windows.Forms.ToolStripMenuItem hudFind;
        private System.Windows.Forms.ToolStripMenuItem hudcategories;
        private System.Windows.Forms.ToolStripMenuItem hudEverything;
        private System.Windows.Forms.ToolStripMenuItem hudFirstdish;
        private System.Windows.Forms.ToolStripMenuItem hudSeconddish;
        private System.Windows.Forms.ToolStripMenuItem hudDessert;
        private System.Windows.Forms.ToolStripMenuItem hudDrinks;
        private System.Windows.Forms.ToolStripMenuItem hudHelp;
        private System.Windows.Forms.ToolStripMenuItem hudAbout;
        private System.Windows.Forms.ToolStripMenuItem hudInstrucrion;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Label lblSort;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnFirstdish;
        private System.Windows.Forms.Button btnSeconddish;
        private System.Windows.Forms.Button btnDessert;
        private System.Windows.Forms.Button btnDrinks;
        private System.Windows.Forms.ComboBox cmbName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbPrice;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.Label lblAdd;
        private System.Windows.Forms.Label lblAdd2;
        private System.Windows.Forms.TextBox txtForName;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnReset2;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtForPrice;
        private System.Windows.Forms.TextBox txtForUnit;
        private System.Windows.Forms.ComboBox cmbForCategory;
    }
}

