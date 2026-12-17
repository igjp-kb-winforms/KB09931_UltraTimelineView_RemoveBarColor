using Infragistics.Win.UltraWinSchedule;
using System.Data;

namespace KB9931_WinFormsApp1;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        // 予定およびオーナーのデータ バインディングに必要なサンプル データを取得します
        DataSet ds = GetSampleData();

        // 未指定のオーナーを非表示にします
        ultraCalendarInfo1.Owners.UnassignedOwner.Visible = false;

        // ultraCalendarInfo を Appointments データ テーブルにバインドします
        ultraCalendarInfo1.DataBindingsForAppointments.DataSource = ds.Tables["Appointments"];

        // ultraCalendarInfo を Owners データ テーブルにバインドします
        ultraCalendarInfo1.DataBindingsForOwners.DataSource = ds.Tables["Owners"];

        // Appointments データ バインディング プロパティを UltraCalendarInfo に設定します
        ultraCalendarInfo1.DataBindingsForAppointments.StartDateTimeMember = "StartTime";
        ultraCalendarInfo1.DataBindingsForAppointments.EndDateTimeMember = "EndTime";
        ultraCalendarInfo1.DataBindingsForAppointments.SubjectMember = "Subject";
        ultraCalendarInfo1.DataBindingsForAppointments.OwnerKeyMember = "OwnerKey";

        // Owners データ バインディング プロパティを UltraCalendarInfo に設定します
        ultraCalendarInfo1.DataBindingsForOwners.KeyMember = "OwnerKey";
        ultraCalendarInfo1.DataBindingsForOwners.NameMember = "Name";

        ultraTimelineView1.CalendarInfo = ultraCalendarInfo1;
        ultraTimelineView1.MaximumOwnersInView = 4;
        ultraTimelineView1.EnsureDateTimeVisible(DateTime.Today.AddHours(7));
        ultraTimelineView1.PrimaryInterval = new TimeInterval(30, TimeIntervalUnits.Minutes);

        // 予定の上に表示される太い青い線を透明色に設定する。
        ultraCalendarInfo1.Appointments[0].BarColor = Color.Transparent;
    }

    private DataSet GetSampleData()
    {
        DataSet theDataSet = new DataSet();

        // Appointments DataTable を作成します
        DataTable theAppointments = theDataSet.Tables.Add("Appointments");
        theAppointments.Columns.Add("AppointmentID", typeof(int));
        theAppointments.Columns.Add("StartTime", typeof(DateTime));
        theAppointments.Columns.Add("EndTime", typeof(DateTime));
        theAppointments.Columns.Add("Subject", typeof(string));
        theAppointments.Columns.Add("OwnerKey", typeof(string));

        // Appointments サンプル データを追加します
        theAppointments.Rows.Add(new object[] { "1", DateTime.Today.AddHours(9), DateTime.Today.AddHours(10), "Sprint Review", "Charlie" });
        theAppointments.Rows.Add(new object[] { "1", DateTime.Today.AddHours(8), DateTime.Today.AddHours(8).AddMinutes(30), "Scrum Meet", "Jamie" });
        theAppointments.Rows.Add(new object[] { "1", DateTime.Today.AddHours(9), DateTime.Today.AddHours(9).AddMinutes(30), "Status Meeting", "Lukas" });
        theAppointments.Rows.Add(new object[] { "1", DateTime.Today.AddHours(8).AddMinutes(45), DateTime.Today.AddHours(9), "Feature Review", "Lopez" });

        // Owners DataTable を作成します
        DataTable theOwners = theDataSet.Tables.Add("Owners");
        theOwners.Columns.Add("OwnerID", typeof(int));
        theOwners.Columns.Add("Name", typeof(string));
        theOwners.Columns.Add("OwnerKey", typeof(string));

        // Owners サンプル データを追加します
        theOwners.Rows.Add(new object[] { "1", "Maria Charlie", "Charlie" });
        theOwners.Rows.Add(new object[] { "2", "John Jamie", "Jamie" });
        theOwners.Rows.Add(new object[] { "3", "Matthew Lukas", "Lukas" });
        theOwners.Rows.Add(new object[] { "4", "Leah Lopez", "Lopez" });

        return theDataSet;
    }
}