using LogisticsDesktop.BLL.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LogisticsDesktop.GUI.Forms;

public partial class FrmDriver : Form
{
    private readonly IDriverService _driverService;

    public FrmDriver(IDriverService driverService)
    {
        InitializeComponent();
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        Text = "Quản lý tài xế";
    }
}
