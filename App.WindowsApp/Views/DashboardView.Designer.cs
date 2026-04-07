namespace App.WinForms.Views
{
    partial class DashboardView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ListViewItem listViewItem1 = new ListViewItem("Stock");
            ListViewItem listViewItem2 = new ListViewItem("produ....");
            ListViewItem listViewItem3 = new ListViewItem("Stock");
            ListViewItem listViewItem4 = new ListViewItem("Order");
            ListViewItem listViewItem5 = new ListViewItem("Custo");
            ListViewItem listViewItem6 = new ListViewItem("Total");
            ListViewItem listViewItem7 = new ListViewItem("Status");
            pnlStock = new Panel();
            lblLowStock = new Label();
            pnlLowStock = new Panel();
            lvStock = new ListView();
            lvproduct = new ListView();
            flpKPIs = new FlowLayoutPanel();
            pnlSales = new Panel();
            lblSalesV = new Label();
            lblSalesT = new Label();
            pnlOrder = new Panel();
            lblOrderV = new Label();
            lblOrderT = new Label();
            PnlRevenu = new Panel();
            lblRevenuV = new Label();
            lblRevenuT = new Label();
            tblDashboard = new TableLayoutPanel();
            pnlRecentOrders = new Panel();
            lblRecentOrders = new Label();
            pnlRecentOrder = new Panel();
            lvRecentStock = new ListView();
            listView4 = new ListView();
            colProduct = new ColumnHeader();
            colStock = new ColumnHeader();
            colOrderid = new ColumnHeader();
            colCustomer = new ColumnHeader();
            colTotal = new ColumnHeader();
            colStatus = new ColumnHeader();
            pnlStock.SuspendLayout();
            pnlLowStock.SuspendLayout();
            flpKPIs.SuspendLayout();
            pnlSales.SuspendLayout();
            pnlOrder.SuspendLayout();
            PnlRevenu.SuspendLayout();
            tblDashboard.SuspendLayout();
            pnlRecentOrders.SuspendLayout();
            pnlRecentOrder.SuspendLayout();
            SuspendLayout();
            // 
            // pnlStock
            // 
            pnlStock.BackColor = Color.White;
            pnlStock.Controls.Add(lblLowStock);
            pnlStock.Controls.Add(pnlLowStock);
            pnlStock.Dock = DockStyle.Fill;
            pnlStock.Location = new Point(3, 154);
            pnlStock.Margin = new Padding(3, 4, 3, 4);
            pnlStock.Name = "pnlStock";
            pnlStock.Size = new Size(1044, 351);
            pnlStock.TabIndex = 4;
            pnlStock.Paint += pnlStock_Paint;
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.BackColor = Color.White;
            lblLowStock.Location = new Point(36, 78);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(76, 20);
            lblLowStock.TabIndex = 6;
            lblLowStock.Text = "Low Stock";
            // 
            // pnlLowStock
            // 
            pnlLowStock.Anchor = AnchorStyles.None;
            pnlLowStock.BackColor = Color.White;
            pnlLowStock.BorderStyle = BorderStyle.FixedSingle;
            pnlLowStock.Controls.Add(lvStock);
            pnlLowStock.Controls.Add(lvproduct);
            pnlLowStock.Location = new Point(37, 125);
            pnlLowStock.Margin = new Padding(3, 4, 3, 4);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(971, 101);
            pnlLowStock.TabIndex = 5;
            // 
            // lvStock
            // 
            lvStock.BorderStyle = BorderStyle.None;
            lvStock.Items.AddRange(new ListViewItem[] { listViewItem1 });
            lvStock.Location = new Point(69, 24);
            lvStock.Margin = new Padding(3, 4, 3, 4);
            lvStock.Name = "lvStock";
            lvStock.Size = new Size(63, 35);
            lvStock.TabIndex = 2;
            lvStock.UseCompatibleStateImageBehavior = false;
            // 
            // lvproduct
            // 
            lvproduct.BorderStyle = BorderStyle.None;
            lvproduct.Items.AddRange(new ListViewItem[] { listViewItem2 });
            lvproduct.Location = new Point(18, 24);
            lvproduct.Margin = new Padding(3, 4, 3, 4);
            lvproduct.Name = "lvproduct";
            lvproduct.Size = new Size(166, 62);
            lvproduct.TabIndex = 1;
            lvproduct.Tag = "";
            lvproduct.UseCompatibleStateImageBehavior = false;
            // 
            // flpKPIs
            // 
            flpKPIs.Controls.Add(pnlSales);
            flpKPIs.Controls.Add(pnlOrder);
            flpKPIs.Controls.Add(PnlRevenu);
            flpKPIs.Dock = DockStyle.Fill;
            flpKPIs.Location = new Point(3, 4);
            flpKPIs.Margin = new Padding(3, 4, 3, 4);
            flpKPIs.Name = "flpKPIs";
            flpKPIs.Size = new Size(1044, 142);
            flpKPIs.TabIndex = 0;
            // 
            // pnlSales
            // 
            pnlSales.BackColor = Color.White;
            pnlSales.Controls.Add(lblSalesV);
            pnlSales.Controls.Add(lblSalesT);
            pnlSales.Location = new Point(3, 4);
            pnlSales.Margin = new Padding(3, 4, 3, 4);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(200, 125);
            pnlSales.TabIndex = 0;
            // 
            // lblSalesV
            // 
            lblSalesV.AutoSize = true;
            lblSalesV.Location = new Point(99, 50);
            lblSalesV.Name = "lblSalesV";
            lblSalesV.Size = new Size(33, 20);
            lblSalesV.TabIndex = 1;
            lblSalesV.Text = "163";
            // 
            // lblSalesT
            // 
            lblSalesT.AutoSize = true;
            lblSalesT.Location = new Point(23, 50);
            lblSalesT.Name = "lblSalesT";
            lblSalesT.Size = new Size(43, 20);
            lblSalesT.TabIndex = 0;
            lblSalesT.Text = "Sales";
            // 
            // pnlOrder
            // 
            pnlOrder.BackColor = Color.White;
            pnlOrder.Controls.Add(lblOrderV);
            pnlOrder.Controls.Add(lblOrderT);
            pnlOrder.Location = new Point(209, 4);
            pnlOrder.Margin = new Padding(3, 4, 3, 4);
            pnlOrder.Name = "pnlOrder";
            pnlOrder.Size = new Size(200, 125);
            pnlOrder.TabIndex = 1;
            // 
            // lblOrderV
            // 
            lblOrderV.AutoSize = true;
            lblOrderV.Location = new Point(114, 50);
            lblOrderV.Name = "lblOrderV";
            lblOrderV.Size = new Size(25, 20);
            lblOrderV.TabIndex = 1;
            lblOrderV.Text = "33";
            // 
            // lblOrderT
            // 
            lblOrderT.AutoSize = true;
            lblOrderT.Location = new Point(32, 50);
            lblOrderT.Name = "lblOrderT";
            lblOrderT.Size = new Size(53, 20);
            lblOrderT.TabIndex = 0;
            lblOrderT.Text = "Orders";
            // 
            // PnlRevenu
            // 
            PnlRevenu.BackColor = Color.White;
            PnlRevenu.Controls.Add(lblRevenuV);
            PnlRevenu.Controls.Add(lblRevenuT);
            PnlRevenu.Location = new Point(415, 4);
            PnlRevenu.Margin = new Padding(3, 4, 3, 4);
            PnlRevenu.Name = "PnlRevenu";
            PnlRevenu.Size = new Size(200, 125);
            PnlRevenu.TabIndex = 2;
            // 
            // lblRevenuV
            // 
            lblRevenuV.AutoSize = true;
            lblRevenuV.Location = new Point(99, 50);
            lblRevenuV.Name = "lblRevenuV";
            lblRevenuV.Size = new Size(78, 20);
            lblRevenuV.TabIndex = 1;
            lblRevenuV.Text = "37,356PKR";
            // 
            // lblRevenuT
            // 
            lblRevenuT.AutoSize = true;
            lblRevenuT.Location = new Point(23, 50);
            lblRevenuT.Name = "lblRevenuT";
            lblRevenuT.Size = new Size(57, 20);
            lblRevenuT.TabIndex = 0;
            lblRevenuT.Text = "Revenu";
            // 
            // tblDashboard
            // 
            tblDashboard.BackColor = Color.White;
            tblDashboard.ColumnCount = 1;
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tblDashboard.Controls.Add(flpKPIs, 0, 0);
            tblDashboard.Controls.Add(pnlStock, 0, 1);
            tblDashboard.Controls.Add(pnlRecentOrders, 0, 2);
            tblDashboard.Dock = DockStyle.Fill;
            tblDashboard.Location = new Point(0, 0);
            tblDashboard.Margin = new Padding(3, 4, 3, 4);
            tblDashboard.Name = "tblDashboard";
            tblDashboard.RowCount = 3;
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tblDashboard.Size = new Size(1050, 869);
            tblDashboard.TabIndex = 0;
            tblDashboard.Paint += tableLayoutPanel1_Paint;
            // 
            // pnlRecentOrders
            // 
            pnlRecentOrders.Controls.Add(lblRecentOrders);
            pnlRecentOrders.Controls.Add(pnlRecentOrder);
            pnlRecentOrders.Dock = DockStyle.Fill;
            pnlRecentOrders.Location = new Point(3, 513);
            pnlRecentOrders.Margin = new Padding(3, 4, 3, 4);
            pnlRecentOrders.Name = "pnlRecentOrders";
            pnlRecentOrders.Size = new Size(1044, 352);
            pnlRecentOrders.TabIndex = 5;
            // 
            // lblRecentOrders
            // 
            lblRecentOrders.AutoSize = true;
            lblRecentOrders.Location = new Point(36, 78);
            lblRecentOrders.Name = "lblRecentOrders";
            lblRecentOrders.Size = new Size(102, 20);
            lblRecentOrders.TabIndex = 6;
            lblRecentOrders.Text = "Recent Orders";
            // 
            // pnlRecentOrder
            // 
            pnlRecentOrder.Anchor = AnchorStyles.None;
            pnlRecentOrder.BackColor = Color.White;
            pnlRecentOrder.BorderStyle = BorderStyle.FixedSingle;
            pnlRecentOrder.Controls.Add(lvRecentStock);
            pnlRecentOrder.Controls.Add(listView4);
            pnlRecentOrder.Location = new Point(37, 126);
            pnlRecentOrder.Margin = new Padding(3, 4, 3, 4);
            pnlRecentOrder.Name = "pnlRecentOrder";
            pnlRecentOrder.Size = new Size(971, 101);
            pnlRecentOrder.TabIndex = 4;
            // 
            // lvRecentStock
            // 
            lvRecentStock.BorderStyle = BorderStyle.None;
            lvRecentStock.Items.AddRange(new ListViewItem[] { listViewItem3 });
            lvRecentStock.Location = new Point(69, 24);
            lvRecentStock.Margin = new Padding(3, 4, 3, 4);
            lvRecentStock.Name = "lvRecentStock";
            lvRecentStock.Size = new Size(63, 35);
            lvRecentStock.TabIndex = 2;
            lvRecentStock.UseCompatibleStateImageBehavior = false;
            // 
            // listView4
            // 
            listView4.BorderStyle = BorderStyle.None;
            listView4.Items.AddRange(new ListViewItem[] { listViewItem4, listViewItem5, listViewItem6, listViewItem7 });
            listView4.Location = new Point(18, 24);
            listView4.Margin = new Padding(3, 4, 3, 4);
            listView4.Name = "listView4";
            listView4.Size = new Size(404, 59);
            listView4.TabIndex = 1;
            listView4.Tag = "";
            listView4.UseCompatibleStateImageBehavior = false;
            // 
            // colProduct
            // 
            colProduct.Text = "Product";
            // 
            // colStock
            // 
            colStock.Text = "Stock";
            // 
            // colOrderid
            // 
            colOrderid.Text = "Order Id";
            // 
            // colCustomer
            // 
            colCustomer.Text = "Customer";
            // 
            // colTotal
            // 
            colTotal.DisplayIndex = 1;
            colTotal.Text = "Total";
            // 
            // colStatus
            // 
            colStatus.Text = "Status";
            // 
            // DashboradView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tblDashboard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DashboradView";
            Size = new Size(1050, 869);
            pnlStock.ResumeLayout(false);
            pnlStock.PerformLayout();
            pnlLowStock.ResumeLayout(false);
            flpKPIs.ResumeLayout(false);
            pnlSales.ResumeLayout(false);
            pnlSales.PerformLayout();
            pnlOrder.ResumeLayout(false);
            pnlOrder.PerformLayout();
            PnlRevenu.ResumeLayout(false);
            PnlRevenu.PerformLayout();
            tblDashboard.ResumeLayout(false);
            pnlRecentOrders.ResumeLayout(false);
            pnlRecentOrders.PerformLayout();
            pnlRecentOrder.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlStock;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.FlowLayoutPanel flpKPIs;
        private System.Windows.Forms.Panel pnlSales;
        private System.Windows.Forms.Label lblSalesV;
        private System.Windows.Forms.Label lblSalesT;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Label lblOrderV;
        private System.Windows.Forms.Label lblOrderT;
        private System.Windows.Forms.Panel PnlRevenu;
        private System.Windows.Forms.Label lblRevenuV;
        private System.Windows.Forms.Label lblRevenuT;
        private System.Windows.Forms.TableLayoutPanel tblDashboard;
        private System.Windows.Forms.Panel pnlRecentOrders;
        private System.Windows.Forms.Label lblRecentOrders;
        private System.Windows.Forms.Panel pnlRecentOrder;
        private System.Windows.Forms.ListView lvRecentStock;
        private System.Windows.Forms.ListView listView4;
        private System.Windows.Forms.ColumnHeader colProduct;
        private System.Windows.Forms.ColumnHeader colStock;
        private System.Windows.Forms.ColumnHeader colOrderid;
        private System.Windows.Forms.ColumnHeader colCustomer;
        private System.Windows.Forms.ColumnHeader colTotal;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.ListView lvStock;
        private System.Windows.Forms.ListView lvproduct;
    }
}
