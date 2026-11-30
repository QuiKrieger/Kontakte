namespace Kontakte
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label kontaktIDLabel;
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label firmaLabel;
            System.Windows.Forms.Label telefonLabel;
            System.Windows.Forms.Label emailLabel;
            System.Windows.Forms.Label kundeLabel;
            System.Windows.Forms.Label anrufLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.kontakteDBDataSet = new Kontakte.KontakteDBDataSet();
            this.personenBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.personenTableAdapter = new Kontakte.KontakteDBDataSetTableAdapters.PersonenTableAdapter();
            this.tableAdapterManager = new Kontakte.KontakteDBDataSetTableAdapters.TableAdapterManager();
            this.personenBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.personenBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.kontaktIDTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.firmaTextBox = new System.Windows.Forms.TextBox();
            this.telefonTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.kundeCheckBox = new System.Windows.Forms.CheckBox();
            this.anrufDateTimePicker = new System.Windows.Forms.DateTimePicker();
            kontaktIDLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            firmaLabel = new System.Windows.Forms.Label();
            telefonLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            kundeLabel = new System.Windows.Forms.Label();
            anrufLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kontakteDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personenBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personenBindingNavigator)).BeginInit();
            this.personenBindingNavigator.SuspendLayout();
            this.SuspendLayout();
            // 
            // kontaktIDLabel
            // 
            kontaktIDLabel.AutoSize = true;
            kontaktIDLabel.Location = new System.Drawing.Point(32, 98);
            kontaktIDLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            kontaktIDLabel.Name = "kontaktIDLabel";
            kontaktIDLabel.Size = new System.Drawing.Size(153, 32);
            kontaktIDLabel.TabIndex = 2;
            kontaktIDLabel.Text = "Kontakt ID:";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(32, 160);
            nameLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(97, 32);
            nameLabel.TabIndex = 4;
            nameLabel.Text = "Name:";
            // 
            // firmaLabel
            // 
            firmaLabel.AutoSize = true;
            firmaLabel.Location = new System.Drawing.Point(32, 222);
            firmaLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            firmaLabel.Name = "firmaLabel";
            firmaLabel.Size = new System.Drawing.Size(94, 32);
            firmaLabel.TabIndex = 6;
            firmaLabel.Text = "Firma:";
            // 
            // telefonLabel
            // 
            telefonLabel.AutoSize = true;
            telefonLabel.Location = new System.Drawing.Point(32, 284);
            telefonLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            telefonLabel.Name = "telefonLabel";
            telefonLabel.Size = new System.Drawing.Size(118, 32);
            telefonLabel.TabIndex = 8;
            telefonLabel.Text = "Telefon:";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Location = new System.Drawing.Point(32, 346);
            emailLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(94, 32);
            emailLabel.TabIndex = 10;
            emailLabel.Text = "Email:";
            // 
            // kundeLabel
            // 
            kundeLabel.AutoSize = true;
            kundeLabel.Location = new System.Drawing.Point(32, 413);
            kundeLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            kundeLabel.Name = "kundeLabel";
            kundeLabel.Size = new System.Drawing.Size(105, 32);
            kundeLabel.TabIndex = 12;
            kundeLabel.Text = "Kunde:";
            // 
            // anrufLabel
            // 
            anrufLabel.AutoSize = true;
            anrufLabel.Location = new System.Drawing.Point(512, 413);
            anrufLabel.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            anrufLabel.Name = "anrufLabel";
            anrufLabel.Size = new System.Drawing.Size(90, 32);
            anrufLabel.TabIndex = 14;
            anrufLabel.Text = "Anruf:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(651, 91);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(629, 267);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // kontakteDBDataSet
            // 
            this.kontakteDBDataSet.DataSetName = "KontakteDBDataSet";
            this.kontakteDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // personenBindingSource
            // 
            this.personenBindingSource.DataMember = "Personen";
            this.personenBindingSource.DataSource = this.kontakteDBDataSet;
            // 
            // personenTableAdapter
            // 
            this.personenTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.PersonenTableAdapter = this.personenTableAdapter;
            this.tableAdapterManager.UpdateOrder = Kontakte.KontakteDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // personenBindingNavigator
            // 
            this.personenBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.personenBindingNavigator.BindingSource = this.personenBindingSource;
            this.personenBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.personenBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.personenBindingNavigator.ImageScalingSize = new System.Drawing.Size(40, 40);
            this.personenBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.personenBindingNavigatorSaveItem});
            this.personenBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.personenBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.personenBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.personenBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.personenBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.personenBindingNavigator.Name = "personenBindingNavigator";
            this.personenBindingNavigator.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.personenBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.personenBindingNavigator.Size = new System.Drawing.Size(1315, 51);
            this.personenBindingNavigator.TabIndex = 1;
            this.personenBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorAddNewItem.Text = "Neu hinzufügen";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(109, 44);
            this.bindingNavigatorCountItem.Text = "von {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Die Gesamtanzahl der Elemente.";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorDeleteItem.Text = "Löschen";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorMoveFirstItem.Text = "Erste verschieben";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorMovePreviousItem.Text = "Vorherige verschieben";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 51);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(127, 47);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Aktuelle Position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 51);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorMoveNextItem.Text = "Nächste verschieben";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(58, 44);
            this.bindingNavigatorMoveLastItem.Text = "Letzte verschieben";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 51);
            // 
            // personenBindingNavigatorSaveItem
            // 
            this.personenBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.personenBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("personenBindingNavigatorSaveItem.Image")));
            this.personenBindingNavigatorSaveItem.Name = "personenBindingNavigatorSaveItem";
            this.personenBindingNavigatorSaveItem.Size = new System.Drawing.Size(58, 44);
            this.personenBindingNavigatorSaveItem.Text = "Daten speichern";
            this.personenBindingNavigatorSaveItem.Click += new System.EventHandler(this.personenBindingNavigatorSaveItem_Click);
            // 
            // kontaktIDTextBox
            // 
            this.kontaktIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personenBindingSource, "KontaktID", true));
            this.kontaktIDTextBox.Location = new System.Drawing.Point(211, 91);
            this.kontaktIDTextBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.kontaktIDTextBox.Name = "kontaktIDTextBox";
            this.kontaktIDTextBox.Size = new System.Drawing.Size(388, 38);
            this.kontaktIDTextBox.TabIndex = 3;
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personenBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(211, 153);
            this.nameTextBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(388, 38);
            this.nameTextBox.TabIndex = 5;
            // 
            // firmaTextBox
            // 
            this.firmaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personenBindingSource, "Firma", true));
            this.firmaTextBox.Location = new System.Drawing.Point(211, 215);
            this.firmaTextBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.firmaTextBox.Name = "firmaTextBox";
            this.firmaTextBox.Size = new System.Drawing.Size(388, 38);
            this.firmaTextBox.TabIndex = 7;
            // 
            // telefonTextBox
            // 
            this.telefonTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personenBindingSource, "Telefon", true));
            this.telefonTextBox.Location = new System.Drawing.Point(211, 277);
            this.telefonTextBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.telefonTextBox.Name = "telefonTextBox";
            this.telefonTextBox.Size = new System.Drawing.Size(388, 38);
            this.telefonTextBox.TabIndex = 9;
            // 
            // emailTextBox
            // 
            this.emailTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.personenBindingSource, "Email", true));
            this.emailTextBox.Location = new System.Drawing.Point(211, 339);
            this.emailTextBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(388, 38);
            this.emailTextBox.TabIndex = 11;
            // 
            // kundeCheckBox
            // 
            this.kundeCheckBox.DataBindings.Add(new System.Windows.Forms.Binding("CheckState", this.personenBindingSource, "Kunde", true));
            this.kundeCheckBox.Location = new System.Drawing.Point(211, 401);
            this.kundeCheckBox.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.kundeCheckBox.Name = "kundeCheckBox";
            this.kundeCheckBox.Size = new System.Drawing.Size(285, 57);
            this.kundeCheckBox.TabIndex = 13;
            this.kundeCheckBox.UseVisualStyleBackColor = true;
            this.kundeCheckBox.CheckedChanged += new System.EventHandler(this.kundeCheckBox_CheckedChanged);
            // 
            // anrufDateTimePicker
            // 
            this.anrufDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.personenBindingSource, "Anruf", true));
            this.anrufDateTimePicker.Location = new System.Drawing.Point(691, 403);
            this.anrufDateTimePicker.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.anrufDateTimePicker.Name = "anrufDateTimePicker";
            this.anrufDateTimePicker.Size = new System.Drawing.Size(583, 38);
            this.anrufDateTimePicker.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1315, 484);
            this.Controls.Add(kontaktIDLabel);
            this.Controls.Add(this.kontaktIDTextBox);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(firmaLabel);
            this.Controls.Add(this.firmaTextBox);
            this.Controls.Add(telefonLabel);
            this.Controls.Add(this.telefonTextBox);
            this.Controls.Add(emailLabel);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(kundeLabel);
            this.Controls.Add(this.kundeCheckBox);
            this.Controls.Add(anrufLabel);
            this.Controls.Add(this.anrufDateTimePicker);
            this.Controls.Add(this.personenBindingNavigator);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Pypierfabrik Objekthausen";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kontakteDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personenBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personenBindingNavigator)).EndInit();
            this.personenBindingNavigator.ResumeLayout(false);
            this.personenBindingNavigator.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private KontakteDBDataSet kontakteDBDataSet;
        private System.Windows.Forms.BindingSource personenBindingSource;
        private KontakteDBDataSetTableAdapters.PersonenTableAdapter personenTableAdapter;
        private KontakteDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator personenBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton personenBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox kontaktIDTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox firmaTextBox;
        private System.Windows.Forms.TextBox telefonTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.CheckBox kundeCheckBox;
        private System.Windows.Forms.DateTimePicker anrufDateTimePicker;
    }
}

