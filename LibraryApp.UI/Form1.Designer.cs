
namespace LibraryApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAuthorId;
        private System.Windows.Forms.Label lblPublishYear;
        private System.Windows.Forms.Label lblPageCount;

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthorId;
        private System.Windows.Forms.TextBox txtPublishYear;
        private System.Windows.Forms.TextBox txtPageCount;

        private System.Windows.Forms.DataGridView dgvBooks;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAuthorId = new System.Windows.Forms.Label();
            this.lblPublishYear = new System.Windows.Forms.Label();
            this.lblPageCount = new System.Windows.Forms.Label();

            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtAuthorId = new System.Windows.Forms.TextBox();
            this.txtPublishYear = new System.Windows.Forms.TextBox();
            this.txtPageCount = new System.Windows.Forms.TextBox();

            this.dgvBooks = new System.Windows.Forms.DataGridView();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Library Management System";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // lblTitle
            this.lblTitle.Text = "Kitabın adı:";
            this.lblTitle.Location = new System.Drawing.Point(30, 30);
            this.lblTitle.AutoSize = true;

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(150, 27);
            this.txtTitle.Size = new System.Drawing.Size(200, 25);

            // lblAuthorId
            this.lblAuthorId.Text = "Müəllif ID:";
            this.lblAuthorId.Location = new System.Drawing.Point(30, 75);
            this.lblAuthorId.AutoSize = true;

            // txtAuthorId
            this.txtAuthorId.Location = new System.Drawing.Point(150, 72);
            this.txtAuthorId.Size = new System.Drawing.Size(200, 25);

            // lblPublishYear
            this.lblPublishYear.Text = "Nəşr ili:";
            this.lblPublishYear.Location = new System.Drawing.Point(30, 120);
            this.lblPublishYear.AutoSize = true;

            // txtPublishYear
            this.txtPublishYear.Location = new System.Drawing.Point(150, 117);
            this.txtPublishYear.Size = new System.Drawing.Size(200, 25);

            // lblPageCount
            this.lblPageCount.Text = "Səhifə sayı:";
            this.lblPageCount.Location = new System.Drawing.Point(30, 165);
            this.lblPageCount.AutoSize = true;

            // txtPageCount
            this.txtPageCount.Location = new System.Drawing.Point(150, 162);
            this.txtPageCount.Size = new System.Drawing.Size(200, 25);

            // Buttons
            this.btnAdd.Text = "Əlavə et";
            this.btnAdd.Location = new System.Drawing.Point(400, 27);
            this.btnAdd.Size = new System.Drawing.Size(120, 35);

            this.btnUpdate.Text = "Yenilə";
            this.btnUpdate.Location = new System.Drawing.Point(400, 72);
            this.btnUpdate.Size = new System.Drawing.Size(120, 35);

            this.btnDelete.Text = "Sil";
            this.btnDelete.Location = new System.Drawing.Point(400, 117);
            this.btnDelete.Size = new System.Drawing.Size(120, 35);

            this.btnRefresh.Text = "Siyahını göstər";
            this.btnRefresh.Location = new System.Drawing.Point(400, 162);
            this.btnRefresh.Size = new System.Drawing.Size(120, 35);

            // DataGridView
            this.dgvBooks.Location = new System.Drawing.Point(30, 230);
            this.dgvBooks.Size = new System.Drawing.Size(820, 300);
            this.dgvBooks.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.AllowUserToAddRows = false;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtTitle);

            this.Controls.Add(this.lblAuthorId);
            this.Controls.Add(this.txtAuthorId);

            this.Controls.Add(this.lblPublishYear);
            this.Controls.Add(this.txtPublishYear);

            this.Controls.Add(this.lblPageCount);
            this.Controls.Add(this.txtPageCount);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRefresh);

            this.Controls.Add(this.dgvBooks);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

