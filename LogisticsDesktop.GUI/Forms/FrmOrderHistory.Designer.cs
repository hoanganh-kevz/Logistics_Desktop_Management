#nullable enable

namespace LogisticsDesktop.GUI.Forms;

partial class FrmOrderHistory
{
    private System.ComponentModel.IContainer? components = null;
    private Panel panelHeader = null!;
    private Label lblTitle = null!;
    private Label lblOrderCode = null!;
    private DataGridView dgvHistory = null!;
    private DataGridViewTextBoxColumn colPreviousStatus = null!;
    private DataGridViewTextBoxColumn colNewStatus = null!;
    private DataGridViewTextBoxColumn colChangedAt = null!;
    private DataGridViewTextBoxColumn colNote = null!;
    private Label lblEmpty = null!;
    private Button btnClose = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        panelHeader = new Panel();
        lblTitle = new Label();
        lblOrderCode = new Label();
        dgvHistory = new DataGridView();
        colPreviousStatus = new DataGridViewTextBoxColumn();
        colNewStatus = new DataGridViewTextBoxColumn();
        colChangedAt = new DataGridViewTextBoxColumn();
        colNote = new DataGridViewTextBoxColumn();
        lblEmpty = new Label();
        btnClose = new Button();
        panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
        SuspendLayout();
        //
        // panelHeader
        //
        panelHeader.BackColor = Color.FromArgb(31, 58, 95);
        panelHeader.Controls.Add(lblOrderCode);
        panelHeader.Controls.Add(lblTitle);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1000, 100);
        panelHeader.TabIndex = 0;
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(24, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(457, 32);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "LỊCH SỬ TRẠNG THÁI ĐƠN HÀNG";
        //
        // lblOrderCode
        //
        lblOrderCode.AutoSize = true;
        lblOrderCode.Font = new Font("Segoe UI", 10F);
        lblOrderCode.ForeColor = Color.White;
        lblOrderCode.Location = new Point(27, 59);
        lblOrderCode.Name = "lblOrderCode";
        lblOrderCode.Size = new Size(100, 19);
        lblOrderCode.TabIndex = 1;
        lblOrderCode.Text = "Mã vận đơn:";
        //
        // dgvHistory
        //
        dgvHistory.AllowUserToAddRows = false;
        dgvHistory.AllowUserToDeleteRows = false;
        dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvHistory.AutoGenerateColumns = false;
        dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHistory.BackgroundColor = Color.White;
        dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvHistory.Columns.AddRange(new DataGridViewColumn[]
        {
            colPreviousStatus,
            colNewStatus,
            colChangedAt,
            colNote
        });
        dgvHistory.Location = new Point(20, 120);
        dgvHistory.MultiSelect = false;
        dgvHistory.Name = "dgvHistory";
        dgvHistory.ReadOnly = true;
        dgvHistory.RowHeadersVisible = false;
        dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvHistory.Size = new Size(960, 380);
        dgvHistory.TabIndex = 1;
        //
        // colPreviousStatus
        //
        colPreviousStatus.DataPropertyName = "PreviousStatus";
        colPreviousStatus.HeaderText = "Trạng thái trước";
        colPreviousStatus.Name = "colPreviousStatus";
        colPreviousStatus.ReadOnly = true;
        //
        // colNewStatus
        //
        colNewStatus.DataPropertyName = "NewStatus";
        colNewStatus.HeaderText = "Trạng thái mới";
        colNewStatus.Name = "colNewStatus";
        colNewStatus.ReadOnly = true;
        //
        // colChangedAt
        //
        colChangedAt.DataPropertyName = "ChangedAt";
        colChangedAt.DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm:ss" };
        colChangedAt.HeaderText = "Thời điểm";
        colChangedAt.Name = "colChangedAt";
        colChangedAt.ReadOnly = true;
        //
        // colNote
        //
        colNote.DataPropertyName = "Note";
        colNote.HeaderText = "Ghi chú";
        colNote.Name = "colNote";
        colNote.ReadOnly = true;
        //
        // lblEmpty
        //
        lblEmpty.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblEmpty.BackColor = Color.White;
        lblEmpty.Location = new Point(20, 120);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(960, 380);
        lblEmpty.TabIndex = 2;
        lblEmpty.Text = "Đơn hàng chưa có lịch sử trạng thái.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        //
        // btnClose
        //
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Location = new Point(855, 520);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(125, 36);
        btnClose.TabIndex = 3;
        btnClose.Text = "Đóng";
        btnClose.UseVisualStyleBackColor = true;
        //
        // FrmOrderHistory
        //
        AcceptButton = btnClose;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(1000, 580);
        Controls.Add(btnClose);
        Controls.Add(lblEmpty);
        Controls.Add(dgvHistory);
        Controls.Add(panelHeader);
        MinimumSize = new Size(820, 480);
        Name = "FrmOrderHistory";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Lịch sử trạng thái đơn hàng";
        panelHeader.ResumeLayout(false);
        panelHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
        ResumeLayout(false);
    }
}
