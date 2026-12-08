using MiniCapstone_TechStoreApp.Helper;
using MiniCapstone_TechStoreApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class AdminDashboardContent : Form
    {
        int monthFilterBy;
        private readonly AdminDashboardService adminDashboardService;
        private ServiceHelper services;
        public AdminDashboardContent(ServiceHelper services)
        {
            InitializeComponent();
            this.services = services;
            this.adminDashboardService = services.AdminDashboardService;
            rbtn3Months.Checked = true;
            ConfigureSalesChart();
        }

        private bool IsSafeUi() => !this.IsDisposed && !this.Disposing;

        private async void AdminDashboardContent_Load(object sender, EventArgs e)
        {
            if (!IsSafeUi()) return;
            await LoadRecentOrdersAsync();
            if (!IsSafeUi()) return;
            await LoadSalesOverviewAsync();
            if (!IsSafeUi()) return;
            await LoadDashboardStatisticsAsync();
        }

        private async Task LoadRecentOrdersAsync()
        {
            if (!IsSafeUi()) return;
            loadingIndicatorOrder.Visible = true;
            try
            {
                List<RecentOrderRow> recentOrders = await adminDashboardService.GetRecentOrdersAsync();
                if (!IsSafeUi() || dgvRecentOrders.Columns.Count == 0) return;

                dgvRecentOrders.Rows.Clear();

                foreach (RecentOrderRow order in recentOrders)
                {
                    if (!IsSafeUi()) return;
                    dgvRecentOrders.Rows.Add(
                        order.OrderID,
                        order.CustomerName,
                        order.TotalAmount.ToString("C2"),
                        order.OrderStatus,
                        order.Date.ToLocalTime().ToString("MMM dd, yyyy")
                    );
                }
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Unable to load recent orders: " + ex.Message
                    );
                }
            }
            finally
            {
                if (!this.IsDisposed && !this.Disposing)
                {
                    loadingIndicatorOrder.Visible = false;
                }
            }
        }


        private void ConfigureSalesChart()
        {
            chartSalesOverview.Series.Clear();
            chartSalesOverview.ChartAreas.Clear();
            chartSalesOverview.Legends.Clear();
            chartSalesOverview.Titles.Clear();

            // Chart Area
            ChartArea area = new ChartArea("SalesArea");

            area.BackColor = Color.White;

            // X Axis
            area.AxisX.Title = "Month";
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Font =
                new Font("Segoe UI", 9);

            // Y Axis
            area.AxisY.Title = "Sales (PHP)";
            area.AxisY.LabelStyle.Format = "₱#,##0";
            area.AxisY.MajorGrid.LineColor =
                Color.LightGray;

            area.AxisY.LabelStyle.Font =
                new Font("Segoe UI", 9);

            chartSalesOverview.ChartAreas.Add(area);

            // Chart Title
            chartSalesOverview.Titles.Add("Sales Overview");

            chartSalesOverview.Titles[0].Font =
                new Font("Segoe UI", 12, FontStyle.Bold);

            // Line Series
            Series salesSeries = new Series("Sales");

            salesSeries.ChartType = SeriesChartType.Line;
            salesSeries.ChartArea = "SalesArea";

            salesSeries.Color = Color.MediumSeaGreen;
            salesSeries.BorderWidth = 3;

            salesSeries.MarkerStyle = MarkerStyle.Circle;
            salesSeries.MarkerSize = 8;
            salesSeries.MarkerColor = Color.MediumSeaGreen;

            salesSeries.IsValueShownAsLabel = true;
            salesSeries.LabelFormat = "₱#,##0";

            salesSeries.Font =
                new Font("Segoe UI", 8);

            chartSalesOverview.Series.Add(salesSeries);

            chartSalesOverview.BackColor = Color.White;
        }

        private async Task LoadSalesOverviewAsync()
        {
            if (!IsSafeUi()) return;
            loadingIndicatorSales.Visible = true;
            try
            {
                List<MonthlySalesRow> sales =
                    await adminDashboardService.GetSalesOverviewAsync(monthFilterBy);
                if (!IsSafeUi() || chartSalesOverview.Series.IndexOf("Sales") < 0) return;

                Series series = chartSalesOverview.Series["Sales"];

                series.Points.Clear();

                foreach (MonthlySalesRow item in sales)
                {
                    if (!IsSafeUi()) return;
                    DataPoint point = new DataPoint();

                    point.AxisLabel = item.Month;
                    point.YValues = new double[]
                    {
                (double)item.TotalSales
                    };

                    point.Label = item.TotalSales.ToString("₱#,##0.00");

                    series.Points.Add(point);
                }

                chartSalesOverview.Invalidate();
            }
            catch (Exception ex)
            {
                if (IsSafeUi())
                {
                    MessageBox.Show(
                        this,
                        "Unable to load sales overview: " + ex.Message,
                        "Dashboard Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            finally
            {
                if (!this.IsDisposed && !this.Disposing)
                {
                    loadingIndicatorSales.Visible = false;
                }
            }
        }

        private async Task LoadDashboardStatisticsAsync()
        {
            if (!IsSafeUi()) return;
            decimal totalSales = await adminDashboardService.GetTotalSalesAsync(monthFilterBy);
            if (!IsSafeUi()) return;
            long totalOrders = await adminDashboardService
                .GetPendingOrdersAsync();
            if (!IsSafeUi()) return;

            long newCustomers = await adminDashboardService
                .GetNewCustomersAsync(monthFilterBy);
            if (!IsSafeUi()) return;

            long activeDiscounts = await adminDashboardService
                .GetActiveDiscountsAsync();
            if (!IsSafeUi()) return;

            lblTotalSales.Text = "₱" + totalSales.ToString("N2");
            lblTotalOrders.Text = totalOrders.ToString();
            lblNewCustomers.Text = newCustomers.ToString();
            lblActiveDiscounts.Text = activeDiscounts.ToString();
        }

        private async void rbtn3Months_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbtn3Months.Checked || !IsSafeUi()) return;
            monthFilterBy = 3;
            await LoadSalesOverviewAsync();
            if (!IsSafeUi()) return;
            await LoadDashboardStatisticsAsync();
        }

        private async void rbtn6Months_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbtn6Months.Checked || !IsSafeUi()) return;
            monthFilterBy = 6;
            await LoadSalesOverviewAsync();
            if (!IsSafeUi()) return;
            await LoadDashboardStatisticsAsync();
        }

        private async void rbtn12Months_CheckedChanged(object sender, EventArgs e)
        {
            if (!rbtn12Months.Checked || !IsSafeUi()) return;
            monthFilterBy = 12;
            await LoadSalesOverviewAsync();
            if (!IsSafeUi()) return;
            await LoadDashboardStatisticsAsync();
        }
    }
}





//using MiniCapstone_TechStoreApp.Helper;
//using MiniCapstone_TechStoreApp.Services;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
//using System.Windows.Forms.DataVisualization.Charting;

//namespace MiniCapstone_TechStoreApp.FormsUI
//{
//    public partial class AdminDashboardContent : Form
//    {
//        int monthFilterBy;
//        private readonly AdminDashboardService adminDashboardService;
//        private ServiceHelper services;
//        public AdminDashboardContent(ServiceHelper services)
//        {
//            InitializeComponent();
//            this.services = services;
//            this.adminDashboardService = services.AdminDashboardService;
//            rbtn3Months.Checked = true;
//            ConfigureSalesChart();
//        }

//        private async void AdminDashboardContent_Load(object sender, EventArgs e)
//        {
//            await LoadRecentOrdersAsync();
//            await LoadSalesOverviewAsync();
//            await LoadDashboardStatisticsAsync();
//        }

//        private async Task LoadRecentOrdersAsync()
//        {
//            loadingIndicatorOrder.Visible = true;
//            try
//            {
//                List<RecentOrderRow> recentOrders = await adminDashboardService.GetRecentOrdersAsync();

//                dgvRecentOrders.Rows.Clear();

//                foreach (RecentOrderRow order in recentOrders)
//                {
//                    dgvRecentOrders.Rows.Add(
//                        order.OrderID,
//                        order.CustomerName,
//                        order.TotalAmount.ToString("₱#,##0.00"),
//                        order.OrderStatus,
//                        order.Date.ToLocalTime().ToString("MMM dd, yyyy")
//                    );
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to load recent orders: " + ex.Message
//                );
//            }
//            finally
//            {
//                loadingIndicatorOrder.Visible = false;
//            }
//        }


//        private void ConfigureSalesChart()
//        {
//            chartSalesOverview.Series.Clear();
//            chartSalesOverview.ChartAreas.Clear();
//            chartSalesOverview.Legends.Clear();
//            chartSalesOverview.Titles.Clear();

//            // Chart Area
//            ChartArea area = new ChartArea("SalesArea");

//            area.BackColor = Color.White;

//            // X Axis
//            area.AxisX.Title = "Month";
//            area.AxisX.MajorGrid.Enabled = false;
//            area.AxisX.Interval = 1;
//            area.AxisX.LabelStyle.Font =
//                new Font("Segoe UI", 9);

//            // Y Axis
//            area.AxisY.Title = "Sales (PHP)";
//            area.AxisY.LabelStyle.Format = "₱#,##0";
//            area.AxisY.MajorGrid.LineColor =
//                Color.LightGray;

//            area.AxisY.LabelStyle.Font =
//                new Font("Segoe UI", 9);

//            chartSalesOverview.ChartAreas.Add(area);

//            // Chart Title
//            chartSalesOverview.Titles.Add("Sales Overview");

//            chartSalesOverview.Titles[0].Font =
//                new Font("Segoe UI", 12, FontStyle.Bold);

//            // Line Series
//            Series salesSeries = new Series("Sales");

//            salesSeries.ChartType = SeriesChartType.Line;
//            salesSeries.ChartArea = "SalesArea";

//            salesSeries.Color = Color.MediumSeaGreen;
//            salesSeries.BorderWidth = 3;

//            salesSeries.MarkerStyle = MarkerStyle.Circle;
//            salesSeries.MarkerSize = 8;
//            salesSeries.MarkerColor = Color.MediumSeaGreen;

//            salesSeries.IsValueShownAsLabel = true;
//            salesSeries.LabelFormat = "₱#,##0";

//            salesSeries.Font =
//                new Font("Segoe UI", 8);

//            chartSalesOverview.Series.Add(salesSeries);

//            chartSalesOverview.BackColor = Color.White;
//        }

//        private async Task LoadSalesOverviewAsync()
//        {
//            loadingIndicatorSales.Visible = true;
//            try
//            {
//                List<MonthlySalesRow> sales =
//                    await adminDashboardService.GetSalesOverviewAsync(monthFilterBy);

//                Series series = chartSalesOverview.Series["Sales"];

//                series.Points.Clear();

//                foreach (MonthlySalesRow item in sales)
//                {
//                    DataPoint point = new DataPoint();

//                    point.AxisLabel = item.Month;
//                    point.YValues = new double[]
//                    {
//                (double)item.TotalSales
//                    };

//                    point.Label = item.TotalSales.ToString("₱#,##0.00");

//                    series.Points.Add(point);
//                }

//                chartSalesOverview.Invalidate();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(
//                    "Unable to load sales overview: " + ex.Message,
//                    "Dashboard Error",
//                    MessageBoxButtons.OK,
//                    MessageBoxIcon.Error
//                );
//            }
//            finally
//            {
//                loadingIndicatorSales.Visible = false;
//            }
//        }

//        private async Task LoadDashboardStatisticsAsync()
//        {
//            decimal totalSales = await adminDashboardService.GetTotalSalesAsync(monthFilterBy);
//            long totalOrders = await adminDashboardService
//                .GetPendingOrdersAsync();

//            long newCustomers = await adminDashboardService
//                .GetNewCustomersAsync(monthFilterBy);

//            long activeDiscounts = await adminDashboardService
//                .GetActiveDiscountsAsync();

//            lblTotalSales.Text = "₱" + totalSales.ToString("N2");
//            lblTotalOrders.Text = totalOrders.ToString();
//            lblNewCustomers.Text = newCustomers.ToString();
//            lblActiveDiscounts.Text = activeDiscounts.ToString();
//        }

//        private async void rbtn3Months_CheckedChanged(object sender, EventArgs e)
//        {
//            monthFilterBy = 3;
//            await LoadSalesOverviewAsync();
//            await LoadDashboardStatisticsAsync();
//        }

//        private async void rbtn6Months_CheckedChanged(object sender, EventArgs e)
//        {
//            monthFilterBy = 6;
//            await LoadSalesOverviewAsync();
//            await LoadDashboardStatisticsAsync();
//        }

//        private async void rbtn12Months_CheckedChanged(object sender, EventArgs e)
//        {
//            monthFilterBy = 12;
//            await LoadSalesOverviewAsync();
//            await LoadDashboardStatisticsAsync();
//        }
//    }
//}
